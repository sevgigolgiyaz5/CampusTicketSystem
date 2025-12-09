using CampusTicketSystem.Data;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusTicketSystem.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SupportStaffPerformanceDto?> GetSupportStaffPerformanceAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return null;

            // Set default date range to current week if not specified
            if (!startDate.HasValue || !endDate.HasValue)
            {
                var today = DateTime.UtcNow;
                var dayOfWeek = (int)today.DayOfWeek;
                startDate = today.AddDays(-dayOfWeek);
                endDate = startDate.Value.AddDays(7);
            }

            var tickets = await _context.Tickets
                .Where(t => t.AssignedToUserId == userId && t.CreatedAt >= startDate && t.CreatedAt <= endDate)
                .Include(t => t.Comments)
                .ToListAsync();

            var completedTickets = tickets.Where(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed).ToList();
            var openTickets = tickets.Where(t => t.Status == TicketStatus.Open).ToList();
            var inProgressTickets = tickets.Where(t => t.Status == TicketStatus.InProgress).ToList();

            var responseTimeHours = tickets.Any() 
                ? tickets.Where(t => t.AssignedToUserId != null && t.UpdatedAt.HasValue)
                    .Average(t => (t.UpdatedAt!.Value - t.CreatedAt).TotalHours)
                : 0;

            var resolutionTimes = completedTickets
                .Where(t => t.ResolvedAt.HasValue || t.ClosedAt.HasValue)
                .Select(t => (int)((t.ResolvedAt ?? t.ClosedAt ?? DateTime.UtcNow) - t.CreatedAt).TotalMinutes)
                .ToList();

            return new SupportStaffPerformanceDto
            {
                UserId = userId,
                UserName = user.UserName ?? "",
                FullName = user.FullName ?? "",
                CompletedTickets = completedTickets.Count,
                OpenTickets = openTickets.Count,
                InProgressTickets = inProgressTickets.Count,
                AverageResponseTimeHours = responseTimeHours,
                ShortestResolutionMinutes = resolutionTimes.Any() ? resolutionTimes.Min() : 0,
                LongestResolutionMinutes = resolutionTimes.Any() ? resolutionTimes.Max() : 0,
                AverageResolutionTimeHours = resolutionTimes.Any() ? resolutionTimes.Average() / 60.0 : 0,
                ReportDate = DateTime.UtcNow,
                WeekStartDate = startDate.Value,
                WeekEndDate = endDate.Value
            };
        }

        public async Task<List<SupportStaffPerformanceDto>> GetDepartmentStaffPerformanceAsync(int departmentId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var supportUsers = await _context.Users
                .Where(u => u.DepartmentId == departmentId && u.Role == UserRole.Support)
                .ToListAsync();

            var performanceList = new List<SupportStaffPerformanceDto>();

            foreach (var user in supportUsers)
            {
                var performance = await GetSupportStaffPerformanceAsync(user.Id, startDate, endDate);
                if (performance != null)
                    performanceList.Add(performance);
            }

            return performanceList;
        }

        public async Task<DepartmentReportDto?> GetDepartmentReportAsync(int departmentId)
        {
            var department = await _context.Departments.FindAsync(departmentId);
            if (department == null)
                return null;

            var tickets = await _context.Tickets
                .Where(t => t.DepartmentId == departmentId)
                .ToListAsync();

            var resolutionTimes = tickets
                .Where(t => (t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed) && 
                           (t.ResolvedAt.HasValue || t.ClosedAt.HasValue))
                .Select(t => (t.ResolvedAt ?? t.ClosedAt ?? DateTime.UtcNow) - t.CreatedAt)
                .ToList();

            var staffPerformance = await GetDepartmentStaffPerformanceAsync(departmentId);

            return new DepartmentReportDto
            {
                DepartmentId = departmentId,
                DepartmentName = department.Name,
                TotalTickets = tickets.Count,
                OpenTickets = tickets.Count(t => t.Status == TicketStatus.Open),
                InProgressTickets = tickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedTickets = tickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedTickets = tickets.Count(t => t.Status == TicketStatus.Closed),
                AverageResolutionTimeHours = resolutionTimes.Any() ? resolutionTimes.Average(t => t.TotalHours) : 0,
                StaffPerformance = staffPerformance
            };
        }

        public async Task<TicketStatisticsDto> GetTicketStatisticsAsync()
        {
            var tickets = await _context.Tickets.ToListAsync();

            return new TicketStatisticsDto
            {
                TotalTickets = tickets.Count,
                OpenTickets = tickets.Count(t => t.Status == TicketStatus.Open),
                InProgressTickets = tickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedTickets = tickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedTickets = tickets.Count(t => t.Status == TicketStatus.Closed),
                HighPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.High),
                MediumPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.Medium),
                LowPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.Low)
            };
        }

        public async Task<TicketStatisticsDto> GetDepartmentStatisticsAsync(int departmentId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.DepartmentId == departmentId)
                .ToListAsync();

            return new TicketStatisticsDto
            {
                TotalTickets = tickets.Count,
                OpenTickets = tickets.Count(t => t.Status == TicketStatus.Open),
                InProgressTickets = tickets.Count(t => t.Status == TicketStatus.InProgress),
                ResolvedTickets = tickets.Count(t => t.Status == TicketStatus.Resolved),
                ClosedTickets = tickets.Count(t => t.Status == TicketStatus.Closed),
                HighPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.High),
                MediumPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.Medium),
                LowPriorityTickets = tickets.Count(t => t.Priority == TicketPriority.Low)
            };
        }
    }
}
