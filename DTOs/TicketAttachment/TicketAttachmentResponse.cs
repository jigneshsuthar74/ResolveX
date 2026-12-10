namespace ResolveX.DTOs.TicketAttachment
{
    public class TicketAttachmentResponse
    {
        public long AttachmentId { get; set; }

        public int TicketId { get; set; }

        public int UploadedByUserId { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string ContentType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public DateTime UploadedAt { get; set; }
    }
}
