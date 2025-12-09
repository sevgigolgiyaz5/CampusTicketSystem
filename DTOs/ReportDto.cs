namespace CampusTicketSystem.DTOs
{
    public class SupportStaffPerformanceDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int CompletedTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public double AverageResponseTimeHours { get; set; }
        public int ShortestResolutionMinutes { get; set; }
        public int LongestResolutionMinutes { get; set; }
        public double AverageResolutionTimeHours { get; set; }
        public DateTime ReportDate { get; set; }
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
    }

    public class DepartmentReportDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public double AverageResolutionTimeHours { get; set; }
        public List<SupportStaffPerformanceDto> StaffPerformance { get; set; } = new List<SupportStaffPerformanceDto>();
    }

    public class TicketStatisticsDto
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int HighPriorityTickets { get; set; }
        public int MediumPriorityTickets { get; set; }
        public int LowPriorityTickets { get; set; }
    }
}
