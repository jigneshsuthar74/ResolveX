using System;
using System.Collections.Generic;

namespace ResolveX.Models;

public partial class TicketAttachment
{
    public long AttachmentId { get; set; }

    public int TicketId { get; set; }

    public int? UploadedByUserId { get; set; }

    public string OriginalFileName { get; set; } = null!;

    public string StoredFileName { get; set; } = null!;

    public string FilePath { get; set; } = null!;

    public string ContentType { get; set; } = null!;

    public long FileSizeBytes { get; set; }

    public DateTime UploadedAt { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual User? UploadedByUser { get; set; }
}
