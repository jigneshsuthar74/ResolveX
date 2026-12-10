using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Ticket
{
    public class ChangeTicketStatusRequest
    {
        [Required]
        public string NewStatus { get; set; } = string.Empty;

        public string? Remarks { get; set; }
    }
}