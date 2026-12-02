using Ticket_Tracker.API.DTOs;
using Ticket_Tracker.API.Enums;
using Ticket_Tracker.API.Models;
using Ticket_Tracker.API.Repositories.Interfaces;
using Ticket_Tracker.API.Services.Interfaces;

namespace Ticket_Tracker.API.Services
{
    public class TicketManageService : ITicketManageService
    {
        private readonly ITicketManageRepo _ticketManageRepo;
        public TicketManageService(ITicketManageRepo ticketManageRepo)
        {
            _ticketManageRepo = ticketManageRepo;
        }
        public async Task<IEnumerable<Tickets>> GetAllTicketsAsync()
        {
            return await _ticketManageRepo.GetAllTicketsAsync();
        }
        public async Task<Tickets?> GetTicketByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ticket ID.");

            return await _ticketManageRepo.GetTicketByIdAsync(id);
        }

        public async Task<Tickets> CreateTicketAsync(CreateTicketDTO Dto)
        {
            if (Dto.Priority != TicketPriority.Low && Dto.Priority != TicketPriority.Medium && Dto.Priority != TicketPriority.High)
                throw new ArgumentException("Invalid priority value.");

            // Validate Status
            if (Dto.Status < TicketStatus.Open || Dto.Status > TicketStatus.Closed)
                throw new ArgumentException("Invalid ticket status.");

            var ticket = new Tickets
            {
                Title = Dto.Title.Trim(),
                Description = Dto.Description.Trim(),
                Email = Dto.Email.Trim(),
                Priority = Dto.Priority,
                Status = Dto.Status,
                CreatedAt=DateTime.Now
            };

            return await _ticketManageRepo.CreateTicketAsync(ticket);
        }
        public async Task<Tickets?> UpdateTicketAsync(UpdateTicketDTO Dto)
        {
            if (Dto.Id <= 0)
                throw new ArgumentException("Invalid ticket ID.");

            var existingTicket = await _ticketManageRepo.GetTicketByIdAsync(Dto.Id);

            if (existingTicket == null)
                return null;

            existingTicket.Id = Dto.Id;
            existingTicket.Title = Dto.Title.Trim();
            existingTicket.Description = Dto.Description.Trim();
            existingTicket.Email = Dto.Email.Trim();
            existingTicket.Priority = Dto.Priority;
            existingTicket.Status = Dto.Status;

            await _ticketManageRepo.UpdateTicketAsync(existingTicket);

            return existingTicket;
        }
        public async Task<bool> DeleteTicketAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid ticket ID.");

            return await _ticketManageRepo.DeleteTicketAsync(id);
        }
    }
}
