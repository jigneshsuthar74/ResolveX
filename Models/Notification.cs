using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class Notification
{
    public long NotificationId { get; set; }

    public int UserId { get; set; }

    public int? TicketId { get; set; }

    public string Message { get; set; } = null!;

    public string NotificationType { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ReadAt { get; set; }

    public virtual Ticket? Ticket { get; set; }

    public virtual User User { get; set; } = null!;
}
