using CampusTicketSystem.DTOs;

namespace CampusTicketSystem.Services
{
    public interface ICommentService
    {
        Task<CommentDto?> GetCommentByIdAsync(int id);
        Task<List<CommentDto>> GetCommentsByTicketAsync(int ticketId);
        Task<CommentDto?> CreateCommentAsync(CreateCommentDto createCommentDto, string userId);
        Task<CommentDto?> UpdateCommentAsync(int id, UpdateCommentDto updateCommentDto);
        Task<bool> DeleteCommentAsync(int id);
    }
}
