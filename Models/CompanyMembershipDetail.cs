using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class CompanyMembershipDetail
{
    public int MembershipId { get; set; }

    public int CompanyId { get; set; }

    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int? DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public bool IsActive { get; set; }

    public DateTime JoinedAt { get; set; }
}
