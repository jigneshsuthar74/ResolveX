using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public int CompanyId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
