using AutoMapper;
using CampusTicketSystem.Data;
using CampusTicketSystem.DTOs;
using CampusTicketSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusTicketSystem.Services
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly ILogger<TicketService> _logger;

        public TicketService(
            ApplicationDbContext context, 
            IMapper mapper,
            INotificationService notificationService,
            ILogger<TicketService> logger)
        {
            _context = context;
            _mapper = mapper;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task<TicketDto?> GetTicketByIdAsync(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.Id == id);

            return ticket != null ? _mapper.Map<TicketDto>(ticket) : null;
        }

        public async Task<List<TicketDto>> GetAllTicketsAsync()
        {
            var tickets = await _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetTicketsByUserAsync(string userId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.CreatedByUserId == userId)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetTicketsByDepartmentAsync(int departmentId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.DepartmentId == departmentId)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetTicketsAssignedToUserAsync(string userId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.AssignedToUserId == userId)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetOpenTicketsByDepartmentAsync(int departmentId)
        {
            var tickets = await _context.Tickets
                .Where(t => t.DepartmentId == departmentId && t.Status != TicketStatus.Closed)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.Priority)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetTicketsByStatusAsync(TicketStatus status)
        {
            var tickets = await _context.Tickets
                .Where(t => t.Status == status)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<List<TicketDto>> GetTicketsByPriorityAsync(TicketPriority priority)
        {
            var tickets = await _context.Tickets
                .Where(t => t.Priority == priority)
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }

        public async Task<TicketDto?> CreateTicketAsync(CreateTicketDto createTicketDto, string userId)
        {
            _logger.LogInformation("Creating new ticket by user {UserId}", userId);

            var ticket = _mapper.Map<Ticket>(createTicketDto);
            ticket.CreatedByUserId = userId;
            ticket.CreatedAt = DateTime.UtcNow;

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Ticket {TicketId} created successfully", ticket.Id);

            return await GetTicketByIdAsync(ticket.Id);
        }

        public async Task<TicketDto?> UpdateTicketAsync(int id, UpdateTicketDto updateTicketDto)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return null;

            _mapper.Map(updateTicketDto, ticket);
            ticket.UpdatedAt = DateTime.UtcNow;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return await GetTicketByIdAsync(id);
        }

        public async Task<TicketDto?> UpdateTicketStatusAsync(int id, TicketStatus status)
        {
            _logger.LogInformation("Updating ticket {TicketId} status to {Status}", id, status);

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                _logger.LogWarning("Ticket {TicketId} not found", id);
                return null;
            }

            var oldStatus = ticket.Status;
            ticket.Status = status;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (status == TicketStatus.Resolved)
                ticket.ResolvedAt = DateTime.UtcNow;
            else if (status == TicketStatus.Closed)
                ticket.ClosedAt = DateTime.UtcNow;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            // Send notification if ticket is resolved
            if (status == TicketStatus.Resolved && oldStatus != TicketStatus.Resolved)
            {
                _logger.LogInformation("Ticket {TicketId} resolved, sending notification", id);
                var ticketDto = await GetTicketByIdAsync(id);
                if (ticketDto != null)
                {
                    _ = Task.Run(async () => await _notificationService.SendTicketResolvedNotificationAsync(ticketDto));
                }
            }

            return await GetTicketByIdAsync(id);
        }

        public async Task<TicketDto?> AssignTicketAsync(int id, string assignedToUserId)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return null;

            ticket.AssignedToUserId = assignedToUserId;
            ticket.UpdatedAt = DateTime.UtcNow;

            if (ticket.Status == TicketStatus.Open)
                ticket.Status = TicketStatus.InProgress;

            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return await GetTicketByIdAsync(id);
        }

        public async Task<bool> DeleteTicketAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
                return false;

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<TicketDto>> FilterTicketsAsync(int? departmentId, TicketStatus? status, TicketPriority? priority)
        {
            var query = _context.Tickets
                .Include(t => t.Department)
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToUser)
                .Include(t => t.Comments)
                .AsQueryable();

            if (departmentId.HasValue)
                query = query.Where(t => t.DepartmentId == departmentId);

            if (status.HasValue)
                query = query.Where(t => t.Status == status);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority);

            var tickets = await query
                .OrderByDescending(t => t.Priority)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<TicketDto>>(tickets);
        }
    }
}
