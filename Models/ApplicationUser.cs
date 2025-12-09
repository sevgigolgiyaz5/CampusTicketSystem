using Microsoft.AspNetCore.Identity;

namespace CampusTicketSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? StudentNumber { get; set; }
        public UserRole Role { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();
        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public enum UserRole
    {
        Student = 0,
        Academic = 1,
        Staff = 2,
        Support = 3,
        Department = 4,
        Admin = 5
    }
}
