using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;

namespace CampusTicketSystem.Services
{
    public interface IAIService
    {
        Task<AISuggestionDto> GetCategoryAndPrioritySuggestionAsync(string description);
        Task<string> GetTicketSummaryAsync(string title, string description);
        Task<string> GenerateResponseDraftAsync(string ticketDescription, string ticketTitle);
    }

    public class AISuggestionDto
    {
        public int SuggestedDepartmentId { get; set; }
        public string SuggestedDepartmentName { get; set; } = string.Empty;
        public TicketPriority SuggestedPriority { get; set; }
        public string Reasoning { get; set; } = string.Empty;
    }
}

