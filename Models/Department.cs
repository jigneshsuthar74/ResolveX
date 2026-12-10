using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class Department
{
    public int DepartmentId { get; set; }

    public int CompanyId { get; set; }

    public string DepartmentName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CompanyMembership> CompanyMemberships { get; set; } = new List<CompanyMembership>();
}
