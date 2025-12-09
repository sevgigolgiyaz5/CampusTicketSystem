using AutoMapper;
using CampusTicketSystem.Data;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CampusTicketSystem.Services
{
    public class AgentService : IAgentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IAIService _aiService;
        private readonly ICalendarService _calendarService;
        private readonly ITicketService _ticketService;
        private readonly ICommentService _commentService;
        private readonly ILogger<AgentService> _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly RetryPolicyService _retryPolicy;

        public AgentService(
            ApplicationDbContext context,
            IAIService aiService,
            ICalendarService calendarService,
            ITicketService ticketService,
            ICommentService commentService,
            ILogger<AgentService> logger,
            IMapper mapper,
            IConfiguration configuration,
            RetryPolicyService retryPolicy)
        {
            _context = context;
            _aiService = aiService;
            _calendarService = calendarService;
            _ticketService = ticketService;
            _commentService = commentService;
            _logger = logger;
            _mapper = mapper;
            _configuration = configuration;
            _retryPolicy = retryPolicy;
        }

        public async Task<AgentWorkflowResult> ProcessTicketWorkflowAsync(int ticketId, bool autoExecute = false)
        {
            var result = new AgentWorkflowResult();
            result.WorkflowSteps.Add($"Agent workflow başlatıldı: Ticket #{ticketId}");

            try
            {
                _logger.LogInformation("Agent Service: Starting workflow for ticket {TicketId}, AutoExecute: {AutoExecute}", ticketId, autoExecute);

                // Step 1: Ticket'ı analiz et
                result.WorkflowSteps.Add("Adım 1: Ticket açıklaması analiz ediliyor...");
                var analysisResult = await AnalyzeTicketAsync(ticketId);
                result.WorkflowSteps.AddRange(analysisResult.WorkflowSteps);

                if (!analysisResult.Success)
                {
                    result.Success = false;
                    result.Message = "Ticket analizi başarısız oldu.";
                    return result;
                }

                result.SuggestedDepartmentId = analysisResult.SuggestedDepartmentId;
                result.SuggestedPriority = analysisResult.SuggestedPriority;

                // Step 2: Calendar kontrolü (randevu ile ilgiliyse)
                var ticket = await _context.Tickets
                    .Include(t => t.CreatedByUser)
                    .FirstOrDefaultAsync(t => t.Id == ticketId);

                if (ticket != null)
                {
                    var isAppointmentRelated = await _calendarService.CheckIfAppointmentRelatedAsync(ticket.Description);
                    result.Metadata["IsAppointmentRelated"] = isAppointmentRelated;

                    if (isAppointmentRelated)
                    {
                        result.WorkflowSteps.Add("Adım 2: Randevu ile ilgili ticket tespit edildi, Calendar API sorgulanıyor...");
                        _logger.LogInformation("Agent Service: Ticket is appointment-related, querying calendar API");

                        var startDate = DateTime.UtcNow.AddDays(1);
                        var endDate = startDate.AddDays(7);
                        var availableSlots = await _calendarService.GetAvailableSlotsAsync(startDate, endDate, ticket.Department?.Name);

                        if (availableSlots.Any())
                        {
                            var firstSlot = availableSlots.First();
                            result.Metadata["AvailableSlot"] = firstSlot.StartTime;
                            result.WorkflowSteps.Add($"Adım 2.1: Uygun slot bulundu: {firstSlot.StartTime:dd.MM.yyyy HH:mm}");

                            // Calendar event oluştur
                            var eventRequest = new CreateCalendarEventRequest
                            {
                                Title = $"Danışman Randevusu - Ticket #{ticketId}",
                                StartTime = firstSlot.StartTime,
                                EndTime = firstSlot.EndTime,
                                Description = $"Ticket #{ticketId} için danışman randevusu: {ticket.Description}",
                                AttendeeEmail = ticket.CreatedByUser?.Email,
                                Department = ticket.Department?.Name
                            };

                            var calendarEvent = await _calendarService.CreateEventAsync(eventRequest);
                            if (calendarEvent != null)
                            {
                                result.Metadata["CalendarEventId"] = calendarEvent.Id;
                                result.WorkflowSteps.Add($"Adım 2.2: Calendar event oluşturuldu: {calendarEvent.Id}");
                            }
                        }
                    }
                }

                // Step 3: Otomatik güncelleme (eğer autoExecute true ise)
                if (autoExecute && result.SuggestedDepartmentId.HasValue && result.SuggestedPriority.HasValue)
                {
                    result.WorkflowSteps.Add("Adım 3: Ticket otomatik olarak güncelleniyor...");
                    _logger.LogInformation("Agent Service: Auto-executing ticket update");

                    // Ticket'ı doğrudan güncelle (UpdateTicketDto DepartmentId içermiyor)
                    var ticketToUpdate = await _context.Tickets.FindAsync(ticketId);
                    if (ticketToUpdate != null)
                    {
                        ticketToUpdate.DepartmentId = result.SuggestedDepartmentId.Value;
                        ticketToUpdate.Priority = result.SuggestedPriority.Value;
                        ticketToUpdate.UpdatedAt = DateTime.UtcNow;
                        _context.Tickets.Update(ticketToUpdate);
                        await _context.SaveChangesAsync();
                        
                        var updatedTicket = await _ticketService.GetTicketByIdAsync(ticketId);
                        if (updatedTicket != null)
                        {
                            result.WorkflowSteps.Add($"Adım 3.1: Ticket güncellendi - Departman: {updatedTicket.DepartmentName}, Öncelik: {updatedTicket.Priority}");
                        }
                    }
                }

                // Step 4: Intermediate Response oluştur
                result.WorkflowSteps.Add("Adım 4: Intermediate response mesajı oluşturuluyor...");
                result.IntermediateResponse = await GenerateIntermediateResponseAsync(ticketId, result);

                // Step 5: Intermediate response'u comment olarak ekle
                if (!string.IsNullOrEmpty(result.IntermediateResponse) && ticket != null)
                {
                    var commentDto = new CreateCommentDto
                    {
                        TicketId = ticketId,
                        Content = result.IntermediateResponse
                    };

                    // System user olarak ekle (veya özel bir system user ID kullan)
                    var systemUserId = _configuration["System:UserId"] ?? ticket.CreatedByUserId;
                    await _commentService.CreateCommentAsync(commentDto, systemUserId);
                    result.WorkflowSteps.Add("Adım 5: Intermediate response comment olarak eklendi");
                }

                result.Success = true;
                result.Message = "Agent workflow başarıyla tamamlandı.";
                _logger.LogInformation("Agent Service: Workflow completed successfully for ticket {TicketId}", ticketId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Agent Service: Error in workflow for ticket {TicketId}", ticketId);
                result.Success = false;
                result.Message = $"Workflow hatası: {ex.Message}";
                result.WorkflowSteps.Add($"HATA: {ex.Message}");
            }

            return result;
        }

        public async Task<AgentWorkflowResult> AnalyzeTicketAsync(int ticketId)
        {
            var result = new AgentWorkflowResult();

            try
            {
                _logger.LogInformation("Agent Service: Analyzing ticket {TicketId}", ticketId);

                var ticket = await _context.Tickets
                    .Include(t => t.CreatedByUser)
                    .Include(t => t.Department)
                    .FirstOrDefaultAsync(t => t.Id == ticketId);

                if (ticket == null)
                {
                    result.Success = false;
                    result.Message = "Ticket bulunamadı.";
                    return result;
                }

                result.WorkflowSteps.Add($"Ticket bulundu: #{ticket.Id} - {ticket.Title}");

                // Kullanıcının geçmiş ticket'larını kontrol et
                var userTickets = await _context.Tickets
                    .Where(t => t.CreatedByUserId == ticket.CreatedByUserId && t.Id != ticketId)
                    .OrderByDescending(t => t.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                result.Metadata["UserTicketCount"] = userTickets.Count;
                result.WorkflowSteps.Add($"Kullanıcının geçmiş ticket sayısı: {userTickets.Count}");

                // AI ile kategori ve öncelik önerisi al (retry ile)
                result.WorkflowSteps.Add("AI ile kategori ve öncelik analizi yapılıyor...");
                _logger.LogInformation("Agent Service: Getting AI suggestion for ticket {TicketId}", ticketId);

                var aiSuggestion = await _retryPolicy.ExecuteWithRetryAsync(
                    async () => await _aiService.GetCategoryAndPrioritySuggestionAsync(ticket.Description),
                    maxRetries: 3,
                    delaySeconds: 2,
                    fallbackValue: new AISuggestionDto
                    {
                        SuggestedDepartmentId = ticket.DepartmentId,
                        SuggestedDepartmentName = ticket.Department?.Name ?? "Genel",
                        SuggestedPriority = ticket.Priority,
                        Reasoning = "AI çağrısı başarısız, mevcut değerler kullanıldı"
                    });

                result.SuggestedDepartmentId = aiSuggestion.SuggestedDepartmentId;
                result.SuggestedPriority = aiSuggestion.SuggestedPriority;
                result.Metadata["AIReasoning"] = aiSuggestion.Reasoning;

                result.WorkflowSteps.Add($"AI Önerisi - Departman: {aiSuggestion.SuggestedDepartmentName}, Öncelik: {aiSuggestion.SuggestedPriority}, Gerekçe: {aiSuggestion.Reasoning}");

                // Geçmiş ticket'lara göre öncelik ayarlaması
                if (userTickets.Count >= 3)
                {
                    var recentHighPriority = userTickets.Count(t => t.Priority == TicketPriority.High);
                    if (recentHighPriority >= 2 && result.SuggestedPriority == TicketPriority.Low)
                    {
                        result.SuggestedPriority = TicketPriority.Medium;
                        result.WorkflowSteps.Add("Geçmiş ticket'lara göre öncelik Medium'a yükseltildi");
                    }
                }

                result.Success = true;
                result.Message = "Ticket analizi tamamlandı.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Agent Service: Error analyzing ticket {TicketId}", ticketId);
                result.Success = false;
                result.Message = $"Analiz hatası: {ex.Message}";
            }

            return result;
        }

        private async Task<string> GenerateIntermediateResponseAsync(int ticketId, AgentWorkflowResult workflowResult)
        {
            try
            {
                var ticket = await _context.Tickets
                    .Include(t => t.Department)
                    .FirstOrDefaultAsync(t => t.Id == ticketId);

                if (ticket == null)
                    return string.Empty;

                var departmentName = ticket.Department?.Name ?? "İlgili Birim";
                var slaHours = workflowResult.SuggestedPriority switch
                {
                    TicketPriority.High => 4,
                    TicketPriority.Medium => 24,
                    TicketPriority.Low => 72,
                    _ => 24
                };

                var response = $"Merhaba,\n\n" +
                    $"Talebiniz {departmentName} birimine yönlendirilmiştir.\n\n" +
                    $"SLA: {slaHours} saat içinde yanıt verilecektir.\n" +
                    $"Öncelik Seviyesi: {GetPriorityText(workflowResult.SuggestedPriority ?? TicketPriority.Medium)}\n\n";

                if (workflowResult.Metadata.ContainsKey("CalendarEventId"))
                {
                    var slotTime = workflowResult.Metadata.ContainsKey("AvailableSlot") 
                        ? ((DateTime)workflowResult.Metadata["AvailableSlot"]).ToString("dd.MM.yyyy HH:mm")
                        : "yakında";
                    response += $"Danışman randevunuz {slotTime} tarihinde oluşturulmuştur. Detaylar için email'inizi kontrol ediniz.\n\n";
                }

                response += "Saygılarımızla,\nOtomatik Destek Sistemi";

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Agent Service: Error generating intermediate response");
                return "Talebiniz alınmıştır. En kısa sürede yanıt verilecektir.";
            }
        }

        private string GetPriorityText(TicketPriority priority)
        {
            return priority switch
            {
                TicketPriority.High => "Yüksek",
                TicketPriority.Medium => "Orta",
                TicketPriority.Low => "Düşük",
                _ => "Orta"
            };
        }
    }
}

