using CampusTicketSystem.DTOs;

namespace CampusTicketSystem.Services
{
    public interface INotificationService
    {
        Task<bool> SendTicketResolvedNotificationAsync(TicketDto ticket);
    }
}

