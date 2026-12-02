using System.ComponentModel.DataAnnotations;
using Ticket_Tracker.API.Enums;

namespace Ticket_Tracker.API.DTOs
{
    public class CreateTicketDTO
    {
        [Required] 
        public string Title { get; set; }

        [Required] 
        public string Description { get; set; }

        [Required, EmailAddress] 
        public string Email { get; set; }

        [EnumDataType(typeof(TicketPriority))]
        public TicketPriority Priority { get; set; }

        [EnumDataType(typeof(TicketStatus))]
        public TicketStatus Status { get; set; }

    }
    public class UpdateTicketDTO
    {
        [Required] 
        public int Id { get; set; }

        [Required] 
        public string Title { get; set; }

        [Required] 
        public string Description { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [EnumDataType(typeof(TicketPriority))]
        public TicketPriority Priority { get; set; }

        [EnumDataType(typeof(TicketStatus))]
        public TicketStatus Status { get; set; }
    }
}
