using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Ticket
{
    public class CreateTicketRequest
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;
    }
}