using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class SlaPolicy
{
    public int SlaPolicyId { get; set; }

    public int CompanyId { get; set; }

    public string PolicyName { get; set; } = null!;

    public string Priority { get; set; } = null!;

    public int ResponseTargetMinutes { get; set; }

    public int ResolutionTargetMinutes { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
}
