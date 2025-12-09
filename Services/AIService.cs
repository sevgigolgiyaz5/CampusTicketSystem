using CampusTicketSystem.Data;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace CampusTicketSystem.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AIService> _logger;
        private readonly ApplicationDbContext _context;

        public AIService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<AIService> logger,
            ApplicationDbContext context)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            _context = context;
        }

        public async Task<AISuggestionDto> GetCategoryAndPrioritySuggestionAsync(string description)
        {
            try
            {
                _logger.LogInformation("AI Service: Getting category and priority suggestion for description");

                var apiKey = _configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogWarning("OpenAI API key not configured, using fallback logic");
                    return GetFallbackSuggestion(description);
                }

                var departments = await _context.Departments.ToListAsync();
                var departmentNames = string.Join(", ", departments.Select(d => $"{d.Id}:{d.Name}"));

                var prompt = $@"Aşağıdaki ticket açıklamasını analiz et ve en uygun departman ve öncelik seviyesini öner.

Mevcut Departmanlar: {departmentNames}

Ticket Açıklaması: {description}

Lütfen JSON formatında yanıt ver:
{{
  ""departmentId"": <departman_id_numarası>,
  ""departmentName"": ""<departman_adı>"",
  ""priority"": ""Low"" veya ""Medium"" veya ""High"",
  ""reasoning"": ""<kısa_açıklama>""
}}";

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.7,
                    max_tokens = 200
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var responseObj = JsonDocument.Parse(responseContent);
                    var aiResponse = responseObj.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                    _logger.LogInformation("AI Service: Successfully received suggestion from OpenAI (Request Type: CategoryAndPrioritySuggestion, Status: Success)");

                    // Parse AI response
                    var suggestion = ParseAIResponse(aiResponse, departments);
                    return suggestion;
                }
                else
                {
                    _logger.LogWarning("AI Service: OpenAI API call failed (Request Type: CategoryAndPrioritySuggestion, Status: Failed), using fallback");
                    return GetFallbackSuggestion(description);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI Service: Error getting suggestion from OpenAI (Request Type: CategoryAndPrioritySuggestion, Status: Error)");
                return GetFallbackSuggestion(description);
            }
        }

        public async Task<string> GetTicketSummaryAsync(string title, string description)
        {
            try
            {
                _logger.LogInformation("AI Service: Generating ticket summary (Request Type: TicketSummary)");

                var apiKey = _configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    return GetFallbackSummary(title, description);
                }

                var prompt = $@"Aşağıdaki ticket'ı özetle (maksimum 100 kelime):

Başlık: {title}
Açıklama: {description}

Özet:";

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.5,
                    max_tokens = 150
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var responseObj = JsonDocument.Parse(responseContent);
                    var summary = responseObj.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    
                    _logger.LogInformation("AI Service: Successfully generated summary (Request Type: TicketSummary, Status: Success)");
                    return summary ?? GetFallbackSummary(title, description);
                }
                else
                {
                    _logger.LogWarning("AI Service: OpenAI API call failed (Request Type: TicketSummary, Status: Failed)");
                    return GetFallbackSummary(title, description);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI Service: Error generating summary (Request Type: TicketSummary, Status: Error)");
                return GetFallbackSummary(title, description);
            }
        }

        public async Task<string> GenerateResponseDraftAsync(string ticketDescription, string ticketTitle)
        {
            try
            {
                _logger.LogInformation("AI Service: Generating response draft (Request Type: ResponseDraft)");

                var apiKey = _configuration["OpenAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    return GetFallbackResponseDraft();
                }

                var prompt = $@"Aşağıdaki ticket için profesyonel bir destek cevabı taslağı oluştur:

Başlık: {ticketTitle}
Açıklama: {ticketDescription}

Destek cevabı taslağı (kısa ve profesyonel):";

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.7,
                    max_tokens = 200
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var responseObj = JsonDocument.Parse(responseContent);
                    var draft = responseObj.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                    
                    _logger.LogInformation("AI Service: Successfully generated response draft (Request Type: ResponseDraft, Status: Success)");
                    return draft ?? GetFallbackResponseDraft();
                }
                else
                {
                    _logger.LogWarning("AI Service: OpenAI API call failed (Request Type: ResponseDraft, Status: Failed)");
                    return GetFallbackResponseDraft();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI Service: Error generating response draft (Request Type: ResponseDraft, Status: Error)");
                return GetFallbackResponseDraft();
            }
        }

        private AISuggestionDto GetFallbackSuggestion(string description)
        {
            var lowerDescription = description.ToLower();
            var priority = TicketPriority.Medium;

            if (lowerDescription.Contains("acil") || lowerDescription.Contains("hemen") || 
                lowerDescription.Contains("kritik") || lowerDescription.Contains("çalışmıyor"))
            {
                priority = TicketPriority.High;
            }
            else if (lowerDescription.Contains("düşük") || lowerDescription.Contains("önemli değil"))
            {
                priority = TicketPriority.Low;
            }

            return new AISuggestionDto
            {
                SuggestedDepartmentId = 1, // Default to first department
                SuggestedDepartmentName = "Bilişim Teknolojileri",
                SuggestedPriority = priority,
                Reasoning = "Fallback logic kullanıldı - API anahtarı yapılandırılmamış"
            };
        }

        private AISuggestionDto ParseAIResponse(string? aiResponse, List<Department> departments)
        {
            if (string.IsNullOrEmpty(aiResponse))
            {
                return GetFallbackSuggestion("");
            }

            try
            {
                // Try to extract JSON from response
                var jsonStart = aiResponse.IndexOf('{');
                var jsonEnd = aiResponse.LastIndexOf('}');
                if (jsonStart >= 0 && jsonEnd > jsonStart)
                {
                    var json = aiResponse.Substring(jsonStart, jsonEnd - jsonStart + 1);
                    var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    var deptId = root.GetProperty("departmentId").GetInt32();
                    var deptName = root.GetProperty("departmentName").GetString() ?? "";
                    var priorityStr = root.GetProperty("priority").GetString() ?? "Medium";
                    var reasoning = root.GetProperty("reasoning").GetString() ?? "";

                    var priority = Enum.TryParse<TicketPriority>(priorityStr, out var p) ? p : TicketPriority.Medium;
                    var department = departments.FirstOrDefault(d => d.Id == deptId) ?? departments.First();

                    return new AISuggestionDto
                    {
                        SuggestedDepartmentId = department.Id,
                        SuggestedDepartmentName = department.Name,
                        SuggestedPriority = priority,
                        Reasoning = reasoning
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse AI response");
            }

            return GetFallbackSuggestion("");
        }

        private string GetFallbackSummary(string title, string description)
        {
            var summary = description.Length > 100 
                ? description.Substring(0, 100) + "..." 
                : description;
            return $"Özet: {summary}";
        }

        private string GetFallbackResponseDraft()
        {
            return "Merhaba,\n\nTicket'ınızı inceledik. Sorununuzla ilgili çalışmalara başladık. En kısa sürede size geri dönüş yapacağız.\n\nSaygılarımızla,\nDestek Ekibi";
        }
    }
}

