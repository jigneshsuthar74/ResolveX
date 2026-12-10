using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string? ProfileImagePath { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsSoftwareAdmin { get; set; }

    public bool MustChangePassword { get; set; }

    public virtual ICollection<CompanyMembership> CompanyMemberships { get; set; } = new List<CompanyMembership>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Ticket> TicketAssignedAgents { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketAssignment> TicketAssignmentAssignedByUsers { get; set; } = new List<TicketAssignment>();

    public virtual ICollection<TicketAssignment> TicketAssignmentAssignedToUsers { get; set; } = new List<TicketAssignment>();

    public virtual ICollection<TicketAttachment> TicketAttachments { get; set; } = new List<TicketAttachment>();

    public virtual ICollection<TicketComment> TicketComments { get; set; } = new List<TicketComment>();

    public virtual ICollection<Ticket> TicketCreatedByUsers { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
