using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class TicketAssignment
{
    public long AssignmentId { get; set; }

    public int TicketId { get; set; }

    public int? AssignedByUserId { get; set; }

    public int AssignedToUserId { get; set; }

    public DateTime AssignedAt { get; set; }

    public DateTime? UnassignedAt { get; set; }

    public string? Remarks { get; set; }

    public virtual User? AssignedByUser { get; set; }

    public virtual User AssignedToUser { get; set; } = null!;

    public virtual Ticket Ticket { get; set; } = null!;
}
