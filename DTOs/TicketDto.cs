using CampusTicketSystem.Models;

namespace CampusTicketSystem.DTOs
{
    public class TicketDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketStatus Status { get; set; }
        public TicketPriority Priority { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string CreatedByUserId { get; set; } = string.Empty;
        public string CreatedByUserName { get; set; } = string.Empty;
        public string? AssignedToUserId { get; set; }
        public string? AssignedToUserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public int CommentCount { get; set; }
    }

    public class CreateTicketDto
    {
        public string Description { get; set; } = string.Empty; // Only description needed, AI will suggest the rest
        public int? DepartmentId { get; set; } // Optional - AI will suggest if not provided
        public TicketPriority? Priority { get; set; } // Optional - AI will suggest if not provided
        public string? Title { get; set; } // Optional - can be auto-generated from description
    }

    public class UpdateTicketDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; }
    }

    public class AssignTicketDto
    {
        public string AssignedToUserId { get; set; } = string.Empty;
    }

    public class UpdateTicketStatusDto
    {
        public TicketStatus Status { get; set; }
    }
}
