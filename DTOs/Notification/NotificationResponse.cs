namespace ResolveX.DTOs.Notification
{
    public class NotificationResponse
    {
        public long NotificationId { get; set; }

        public int UserId { get; set; }

        public int? TicketId { get; set; }

        public string Message { get; set; } = string.Empty;

        public string NotificationType { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReadAt { get; set; }
    }
}
