using Ticket_Tracker.API.Models;

namespace Ticket_Tracker.API.Repositories.Interfaces
{
    public interface ITicketManageRepo
    {
        Task<IEnumerable<Tickets>> GetAllTicketsAsync();
        Task<Tickets?> GetTicketByIdAsync(int id);

        Task<Tickets> CreateTicketAsync(Tickets ticket);

        Task<Tickets> UpdateTicketAsync(Tickets ticket);

        Task<bool> DeleteTicketAsync(int id);
    }
}
