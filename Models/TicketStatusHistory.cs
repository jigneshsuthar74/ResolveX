using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class TicketStatusHistory
{
    public long HistoryId { get; set; }

    public int TicketId { get; set; }

    public int? ChangedByUserId { get; set; }

    public string? OldStatus { get; set; }

    public string NewStatus { get; set; } = null!;

    public string? Remarks { get; set; }

    public DateTime ChangedAt { get; set; }

    public virtual User? ChangedByUser { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;
}
