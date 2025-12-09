namespace CampusTicketSystem.Services
{
    public interface ICalendarService
    {
        Task<List<CalendarSlot>> GetAvailableSlotsAsync(DateTime startDate, DateTime endDate, string? department = null);
        Task<CalendarEvent?> CreateEventAsync(CreateCalendarEventRequest request);
        Task<bool> CheckIfAppointmentRelatedAsync(string description);
    }

    public class CalendarSlot
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public string? Department { get; set; }
    }

    public class CalendarEvent
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Description { get; set; }
        public string? AttendeeEmail { get; set; }
    }

    public class CreateCalendarEventRequest
    {
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Description { get; set; }
        public string? AttendeeEmail { get; set; }
        public string? Department { get; set; }
    }
}

