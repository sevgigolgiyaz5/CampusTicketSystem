using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;

namespace CampusTicketSystem.Services
{
    public interface IAgentService
    {
        Task<AgentWorkflowResult> ProcessTicketWorkflowAsync(int ticketId, bool autoExecute = false);
        Task<AgentWorkflowResult> AnalyzeTicketAsync(int ticketId);
    }

    public class AgentWorkflowResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? SuggestedDepartmentId { get; set; }
        public TicketPriority? SuggestedPriority { get; set; }
        public string? IntermediateResponse { get; set; }
        public List<string> WorkflowSteps { get; set; } = new();
        public Dictionary<string, object> Metadata { get; set; } = new();
    }
}

