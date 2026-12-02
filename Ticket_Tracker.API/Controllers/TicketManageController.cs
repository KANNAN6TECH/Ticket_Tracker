using Microsoft.AspNetCore.Mvc;
using Ticket_Tracker.API.DTOs;
using Ticket_Tracker.API.Services.Interfaces;

namespace Ticket_Tracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketManageController : ControllerBase
    {
        private readonly ILogger<TicketManageController> _logger;
        private readonly ITicketManageService _ticketManageService;
        public TicketManageController(ILogger<TicketManageController> logger, ITicketManageService ticketManageService)
        {
            _logger = logger;
            _ticketManageService = ticketManageService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Status = true,
                Message = "API is working successfully"
            });
        }

        [HttpGet("AllTicket")]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _ticketManageService.GetAllTicketsAsync();
            return Ok(tickets);
        }

        [HttpGet("TicketId/{id:int}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            var tickets = await _ticketManageService.GetTicketByIdAsync(id);

            if (tickets == null)
                return NotFound(new
                {
                    Message = "Ticket not found."
                });

            return Ok(tickets);
        }

        [HttpPost("CreateTicket")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketDTO dto)
        {
            var ticket = await _ticketManageService.CreateTicketAsync(dto);
            return CreatedAtAction(
                 nameof(GetTicketById),
                 new { id = ticket.Id },
                 ticket
             );
        }
        
        [HttpPut("UpdateTicket")]
        public async Task<IActionResult> UpdateTicket([FromBody] UpdateTicketDTO dto)
        {
            var ticket = await _ticketManageService.UpdateTicketAsync(dto);

            if (ticket == null)
                return NotFound(new
                {
                    Message = "Ticket not found."
                });

            return Ok(new
            {
                Message = "Ticket Updated successfully",
                Ticket = ticket
            });
        }

        [HttpDelete("DeleteTicket/{id:int}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            var result = await _ticketManageService.DeleteTicketAsync(id);

            if (!result)
                return NotFound(new
                {
                    Message = "Ticket not found."
                });

            return Ok(new
            {
                Message = "Ticket deleted successfully"
            });
        }
    }
}
