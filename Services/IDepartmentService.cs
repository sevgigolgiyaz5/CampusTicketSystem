using CampusTicketSystem.DTOs;

namespace CampusTicketSystem.Services
{
    public interface IDepartmentService
    {
        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
        Task<List<DepartmentDto>> GetAllDepartmentsAsync();
        Task<DepartmentDto?> CreateDepartmentAsync(CreateDepartmentDto createDepartmentDto);
        Task<DepartmentDto?> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDepartmentDto);
        Task<bool> DeleteDepartmentAsync(int id);
    }
}
