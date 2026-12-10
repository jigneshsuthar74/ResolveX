using ResolveX.DTOs.TicketAttachment;

namespace ResolveX.Services
{
    public interface ITicketAttachmentService
    {
        Task<TicketAttachmentResponse> UploadAttachmentAsync(
            int ticketId,
            int companyId,
            int userId,
            string role,
            IFormFile file);
        Task<List<TicketAttachmentResponse>> GetTicketAttachmentsAsync(
           int ticketId,
           int companyId,
           int userId,
           string role);

        Task<(byte[] FileBytes, string ContentType, string FileName)>DownloadAttachmentAsync(
        long attachmentId,
        int companyId,
        int userId,
        string role);

        Task DeleteAttachmentAsync(
        long attachmentId,
        int companyId,
        int userId,
        string role);
    }
}
