using Ticket_Tracker.API.Models;
using Ticket_Tracker.API.DTOs;

namespace Ticket_Tracker.API.Services.Interfaces
{
    public interface ITicketManageService
    {
        Task<IEnumerable<Tickets>> GetAllTicketsAsync();
        Task<Tickets?> GetTicketByIdAsync(int id);
        Task<Tickets> CreateTicketAsync(CreateTicketDTO Dto);
        Task<Tickets> UpdateTicketAsync(UpdateTicketDTO Dto);
        Task<bool> DeleteTicketAsync(int id);
    }
}
