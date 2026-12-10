using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Ticket
{
    public class UpdateTicketRequest
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

    }
}
