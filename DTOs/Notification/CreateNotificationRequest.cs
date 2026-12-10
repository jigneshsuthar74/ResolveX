using System.ComponentModel.DataAnnotations;

namespace ResolveX.DTOs.Notification
{
    public class CreateNotificationRequest
    {
        [Required]
        public int UserId { get; set; }

        public int? TicketId { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public string NotificationType { get; set; } = string.Empty;
    }
}
