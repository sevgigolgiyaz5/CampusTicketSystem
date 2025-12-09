using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;

namespace CampusTicketSystem.Services
{
    public interface ITicketService
    {
        Task<TicketDto?> GetTicketByIdAsync(int id);
        Task<List<TicketDto>> GetAllTicketsAsync();
        Task<List<TicketDto>> GetTicketsByUserAsync(string userId);
        Task<List<TicketDto>> GetTicketsByDepartmentAsync(int departmentId);
        Task<List<TicketDto>> GetTicketsAssignedToUserAsync(string userId);
        Task<List<TicketDto>> GetOpenTicketsByDepartmentAsync(int departmentId);
        Task<List<TicketDto>> GetTicketsByStatusAsync(TicketStatus status);
        Task<List<TicketDto>> GetTicketsByPriorityAsync(TicketPriority priority);
        Task<TicketDto?> CreateTicketAsync(CreateTicketDto createTicketDto, string userId);
        Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketDto updateTicketDto);
        Task<TicketDto?> UpdateTicketStatusAsync(int id, TicketStatus status);
        Task<TicketDto?> AssignTicketAsync(int id, string assignedToUserId);
        Task<bool> DeleteTicketAsync(int id);
        Task<List<TicketDto>> FilterTicketsAsync(int? departmentId, TicketStatus? status, TicketPriority? priority);
    }
}
