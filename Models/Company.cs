using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string CompanyCode { get; set; } = null!;

    public string CompanyEmail { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public bool IsApproved { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public string CompanyType { get; set; } = null!;

    public string? Website { get; set; }

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string ApprovalStatus { get; set; } = null!;

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();

    public virtual ICollection<CompanyMembership> CompanyMemberships { get; set; } = new List<CompanyMembership>();

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual ICollection<SlaPolicy> SlaPolicies { get; set; } = new List<SlaPolicy>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
