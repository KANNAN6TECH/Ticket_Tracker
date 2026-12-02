using Ticket_Tracker.API.Data;
using Ticket_Tracker.API.Models;
using Ticket_Tracker.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ticket_Tracker.API.Repositories
{
    public class TicketManageRepo : ITicketManageRepo
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TicketManageRepo> _logger;
        public TicketManageRepo(AppDbContext context, ILogger<TicketManageRepo> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Tickets>> GetAllTicketsAsync()
        {
            try
            {
                return await _context.Tickets.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving tickets.");
                throw;
            }
        }
        public async Task<Tickets?> GetTicketByIdAsync(int id)
        {
            try
            {
                return await _context.Tickets.FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving tickets.");
                throw;
            }
        }
        public async Task<Tickets> CreateTicketAsync(Tickets ticket)
        {
            try
            {
                _context.Tickets.Add(ticket);
                await _context.SaveChangesAsync();
                return ticket;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a ticket.");
                throw;
            }
        }
        public async Task<Tickets> UpdateTicketAsync(Tickets ticket)
        {
            try
            {
                _context.Tickets.Update(ticket);
                await _context.SaveChangesAsync();
                return ticket;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating a ticket.");
                throw;
            }
        }
        public async Task<bool> DeleteTicketAsync(int id)
        {
            try
            {
                var ticket = await _context.Tickets.FindAsync(id);
                if (ticket == null)
                {
                    return false;
                }
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting a ticket.");
                throw;
            }
        }
    }
}
