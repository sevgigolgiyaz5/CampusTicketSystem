using CampusTicketSystem.DTOs;

namespace CampusTicketSystem.Services
{
    public interface IReportService
    {
        Task<SupportStaffPerformanceDto?> GetSupportStaffPerformanceAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<SupportStaffPerformanceDto>> GetDepartmentStaffPerformanceAsync(int departmentId, DateTime? startDate = null, DateTime? endDate = null);
        Task<DepartmentReportDto?> GetDepartmentReportAsync(int departmentId);
        Task<TicketStatisticsDto> GetTicketStatisticsAsync();
        Task<TicketStatisticsDto> GetDepartmentStatisticsAsync(int departmentId);
    }
}
