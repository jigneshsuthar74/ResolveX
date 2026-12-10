using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Ticket
{
    public class AssignTicketRequest
    {
        [Required]
        public int AssignedToUserId { get; set; }

        public string? Remarks { get; set; }
    }
}