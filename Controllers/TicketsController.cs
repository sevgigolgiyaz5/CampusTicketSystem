using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using CampusTicketSystem.Services;
using System.Linq;
using System.Threading.Tasks;

namespace CampusTicketSystem.Controllers
{
    [Authorize]
    public class TicketsController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly IDepartmentService _departmentService;
        private readonly ICommentService _commentService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IReportService _reportService;
        private readonly IAIService _aiService;
        private readonly IAgentService? _agentService;
        private readonly ILogger<TicketsController> _logger;

        public TicketsController(
            ITicketService ticketService,
            IDepartmentService departmentService,
            ICommentService commentService,
            UserManager<ApplicationUser> userManager,
            IReportService reportService,
            IAIService aiService,
            IAgentService? agentService,
            ILogger<TicketsController> logger)
        {
            _ticketService = ticketService;
            _departmentService = departmentService;
            _commentService = commentService;
            _userManager = userManager;
            _reportService = reportService;
            _aiService = aiService;
            _agentService = agentService;
            _logger = logger;
        }

        /// <summary>
        /// ViewBag.Departments i�in ortak helper
        /// </summary>
        private async Task SetDepartmentsViewBagAsync()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            ViewBag.Departments = departments
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToList();
        }

        // GET: Tickets
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            List<TicketDto> tickets = new();

            if (user.Role == UserRole.Admin)
            {
                tickets = await _ticketService.GetAllTicketsAsync();
            }
            else if (user.Role == UserRole.Department)
            {
                tickets = await _ticketService.GetTicketsByDepartmentAsync(user.DepartmentId ?? 0);
            }
            else if (user.Role == UserRole.Support)
            {
                tickets = await _ticketService.GetTicketsAssignedToUserAsync(user.Id);
            }
            else
            {
                tickets = await _ticketService.GetTicketsByUserAsync(user.Id);
            }

            return View(tickets);
        }

        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            var comments = await _commentService.GetCommentsByTicketAsync(id.Value);
            ViewBag.Comments = comments;

            // Get AI summary and response draft for support staff
            if (User.IsInRole("Admin") || User.IsInRole("Support") || User.IsInRole("Department"))
            {
                try
                {
                    _logger.LogInformation("Generating AI summary for ticket {TicketId}", id.Value);
                    var summary = await _aiService.GetTicketSummaryAsync(ticket.Title, ticket.Description);
                    ViewBag.AISummary = summary;

                    var responseDraft = await _aiService.GenerateResponseDraftAsync(ticket.Description, ticket.Title);
                    ViewBag.AIResponseDraft = responseDraft;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error generating AI summary/response draft");
                    ViewBag.AISummary = "Özet oluşturulamadı.";
                    ViewBag.AIResponseDraft = "Cevap taslağı oluşturulamadı.";
                }
            }

            await SetDepartmentsViewBagAsync();

            return View(ticket);
        }

        // GET: Tickets/Create
        public async Task<IActionResult> Create()
        {
            await SetDepartmentsViewBagAsync();
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTicketDto createTicketDto)
        {
            if (ModelState.IsValid && !string.IsNullOrWhiteSpace(createTicketDto.Description))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                    return Unauthorized();

                // Get AI suggestions if department/priority not provided
                if (!createTicketDto.DepartmentId.HasValue || !createTicketDto.Priority.HasValue)
                {
                    _logger.LogInformation("Getting AI suggestions for ticket creation");
                    var aiSuggestion = await _aiService.GetCategoryAndPrioritySuggestionAsync(createTicketDto.Description);
                    
                    if (!createTicketDto.DepartmentId.HasValue)
                        createTicketDto.DepartmentId = aiSuggestion.SuggestedDepartmentId;
                    
                    if (!createTicketDto.Priority.HasValue)
                        createTicketDto.Priority = aiSuggestion.SuggestedPriority;

                    // Generate title from description if not provided
                    if (string.IsNullOrWhiteSpace(createTicketDto.Title))
                    {
                        createTicketDto.Title = createTicketDto.Description.Length > 50 
                            ? createTicketDto.Description.Substring(0, 50) + "..." 
                            : createTicketDto.Description;
                    }
                }

                var ticket = await _ticketService.CreateTicketAsync(createTicketDto, user.Id);
                if (ticket != null)
                {
                    _logger.LogInformation("Ticket {TicketId} created successfully", ticket.Id);
                    
                    // Agent workflow'u arka planda başlat (opsiyonel - otomatik çalışması için)
                    if (_agentService != null)
                    {
                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await _agentService.ProcessTicketWorkflowAsync(ticket.Id, autoExecute: false);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Error running agent workflow for ticket {TicketId}", ticket.Id);
                            }
                        });
                    }
                    
                    return RedirectToAction(nameof(Details), new { id = ticket.Id });
                }
            }

            // ModelState ge�ersizse dropdown tekrar dolmal�
            await SetDepartmentsViewBagAsync();
            return View(createTicketDto);
        }

        // POST: Tickets/GetAISuggestions
        [HttpPost]
        public async Task<IActionResult> GetAISuggestions([FromBody] dynamic request)
        {
            string description = request?.description?.ToString() ?? request?.ToString() ?? "";
            
            if (string.IsNullOrWhiteSpace(description))
                return BadRequest("Description is required");

            try
            {
                _logger.LogInformation("Getting AI suggestions for description");
                var suggestion = await _aiService.GetCategoryAndPrioritySuggestionAsync(description);
                return Json(suggestion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting AI suggestions");
                return StatusCode(500, "Error getting AI suggestions");
            }
        }

        // GET: Tickets/Edit/5
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            var updateDto = new UpdateTicketDto
            {
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority
            };

            return View(updateDto);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> Edit(int id, UpdateTicketDto updateTicketDto)
        {
            if (ModelState.IsValid)
            {
                var ticket = await _ticketService.UpdateTicketAsync(id, updateTicketDto);
                if (ticket != null)
                    return RedirectToAction(nameof(Details), new { id = ticket.Id });
            }

            return View(updateTicketDto);
        }

        // POST: Tickets/UpdateStatus
        [HttpPost]
        [Authorize(Roles = "Admin,Department,Support")]
        public async Task<IActionResult> UpdateStatus(int id, TicketStatus status)
        {
            var ticket = await _ticketService.UpdateTicketStatusAsync(id, status);
            if (ticket != null)
                return RedirectToAction(nameof(Details), new { id = id });

            return NotFound();
        }

        // POST: Tickets/Assign
        [HttpPost]
        [Authorize(Roles = "Admin,Department")]
        public async Task<IActionResult> Assign(int id, string assignedToUserId)
        {
            var ticket = await _ticketService.AssignTicketAsync(id, assignedToUserId);
            if (ticket != null)
                return RedirectToAction(nameof(Details), new { id = id });

            return NotFound();
        }

        // GET: Tickets/Filter
        public async Task<IActionResult> Filter(int? departmentId, TicketStatus? status, TicketPriority? priority)
        {
            var tickets = await _ticketService.FilterTicketsAsync(departmentId, status, priority);

            await SetDepartmentsViewBagAsync();
            ViewBag.SelectedDepartment = departmentId;
            ViewBag.SelectedStatus = status;
            ViewBag.SelectedPriority = priority;

            return View(nameof(Index), tickets);
        }

        // GET: Tickets/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var ticket = await _ticketService.GetTicketByIdAsync(id.Value);
            if (ticket == null)
                return NotFound();

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ticketService.DeleteTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

