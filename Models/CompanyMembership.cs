using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class CompanyMembership
{
    public int MembershipId { get; set; }

    public int CompanyId { get; set; }

    public int UserId { get; set; }

    public string Role { get; set; } = null!;

    public int? DepartmentId { get; set; }

    public bool IsActive { get; set; }

    public DateTime JoinedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Department? Department { get; set; }

    public virtual User User { get; set; } = null!;
}
