using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.TicketAttachment;
using ResolveX.Models;

namespace ResolveX.Services
{
    public class TicketAttachmentService : ITicketAttachmentService
    {
        private readonly ResolveXDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        public TicketAttachmentService(
            ResolveXDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<TicketAttachmentResponse> UploadAttachmentAsync(
            int ticketId,
            int companyId,
            int userId,
            string role,
            IFormFile file)
        {
            // 1. Validate file
            if (file == null || file.Length == 0)
                throw new ArgumentException("Please select a file.");

            if (file.Length > MaxFileSize)
                throw new ArgumentException("Maximum file size is 5 MB.");

            // 2. Check allowed file extensions
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png" &&
                extension != ".pdf")
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and PDF files are allowed.");
            }

            // 3. Check content type
            string expectedContentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                _ => ""
            };

            if (file.ContentType != expectedContentType)
                throw new ArgumentException("Invalid file content type.");

            // Validate actual file signature
            bool isValidFile = await IsValidFileSignatureAsync(file, extension);

            if (!isValidFile)
                throw new ArgumentException("File content does not match its extension.");

            // 4. Find ticket inside the logged-in user's company
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t =>
                    t.TicketId == ticketId &&
                    t.CompanyId == companyId);

            if (ticket == null)
                throw new KeyNotFoundException("Ticket not found.");

            // 5. Check user permission
            bool hasAccess = role switch
            {
                "Employee" => ticket.CreatedByUserId == userId,

                "Technician" => ticket.AssignedAgentId == userId,

                "CompanyAdmin" => true,

                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException(
                    "You are not allowed to upload attachments to this ticket.");

            // 6. Create a unique server-side filename
            string storedFileName = $"{Guid.NewGuid()}{extension}";

            // 7. Store files outside wwwroot
            string folderPath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "TicketAttachments");

            Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, storedFileName);

            // 8. Save file
            try
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
            }
            catch (IOException)
            {
                throw new InvalidOperationException(
                    "Unable to save the uploaded file. Please try again.");
            }
            catch (UnauthorizedAccessException)
            {
                throw new InvalidOperationException(
                    "Server does not have permission to save the file.");
            }

            // 9. Save attachment information in database
            string relativePath = Path.Combine(
                "App_Data",
                "TicketAttachments",
                storedFileName);

            var attachment = new TicketAttachment
            {
                TicketId = ticketId,
                UploadedByUserId = userId,
                OriginalFileName = Path.GetFileName(file.FileName),
                StoredFileName = storedFileName,
                FilePath = relativePath,
                ContentType = file.ContentType,
                FileSizeBytes = file.Length
            };

            try
            {
                // Save attachment information in database
                _context.TicketAttachments.Add(attachment);

                await _context.SaveChangesAsync();
            }
            catch
            {
                // If database save fails, delete physical file
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                // Send the original error to the caller
                throw;
            }

            // 10. Return response
            return new TicketAttachmentResponse
            {
                AttachmentId = attachment.AttachmentId,
                TicketId = attachment.TicketId,
                UploadedByUserId = userId,
                OriginalFileName = attachment.OriginalFileName,
                ContentType = attachment.ContentType,
                FileSizeBytes = attachment.FileSizeBytes,
                UploadedAt = attachment.UploadedAt
            };
        }

        public async Task<List<TicketAttachmentResponse>> GetTicketAttachmentsAsync(
        int ticketId,
        int companyId,
        int userId,
        string role)
        {
            // 1. Find ticket inside the user's company
            var ticket = await _context.Tickets
                .FirstOrDefaultAsync(t =>
                    t.TicketId == ticketId &&
                    t.CompanyId == companyId);

            if (ticket == null)
                throw new KeyNotFoundException("Ticket not found.");

            // 2. Check user permission
            bool hasAccess = role switch
            {
                "Employee" => ticket.CreatedByUserId == userId,

                "Technician" => ticket.AssignedAgentId == userId,

                "CompanyAdmin" => true,

                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException(
                    "You are not allowed to view attachments for this ticket.");

            // 3. Get attachments from database
            var attachments = await _context.TicketAttachments
                .Where(a => a.TicketId == ticketId)
                .OrderByDescending(a => a.UploadedAt)
                .Select(a => new TicketAttachmentResponse
                {
                    AttachmentId = a.AttachmentId,
                    TicketId = a.TicketId,
                    UploadedByUserId = a.UploadedByUserId ?? 0,
                    OriginalFileName = a.OriginalFileName,
                    ContentType = a.ContentType,
                    FileSizeBytes = a.FileSizeBytes,
                    UploadedAt = a.UploadedAt
                })
                .ToListAsync();

            return attachments;
        }
    
    public async Task<(byte[] FileBytes, string ContentType, string FileName)>
    DownloadAttachmentAsync(
        long attachmentId,
        int companyId,
        int userId,
        string role)
        {
            // 1. Find attachment and its ticket
            var attachment = await _context.TicketAttachments
                .Include(a => a.Ticket)
                .FirstOrDefaultAsync(a =>
                    a.AttachmentId == attachmentId &&
                    a.Ticket.CompanyId == companyId);

            if (attachment == null)
                throw new KeyNotFoundException("Attachment not found.");

            var ticket = attachment.Ticket;

            // 2. Check user permission
            bool hasAccess = role switch
            {
                "Employee" => ticket.CreatedByUserId == userId,

                "Technician" => ticket.AssignedAgentId == userId,

                "CompanyAdmin" => true,

                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException(
                    "You are not allowed to download this attachment.");

            // 3. Build the server-side file path
            string folderPath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "TicketAttachments");

            string fullPath = Path.Combine(
                folderPath,
                attachment.StoredFileName);

            // 4. Check whether physical file exists
            if (!System.IO.File.Exists(fullPath))
                throw new FileNotFoundException("Attachment file not found on server.");

            // 5. Read file bytes
            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(fullPath);

            // 6. Return file information
            return (
                fileBytes,
                attachment.ContentType,
                attachment.OriginalFileName
            );
        }
        public async Task DeleteAttachmentAsync(
    long attachmentId,
    int companyId,
    int userId,
    string role)
        {
            // 1. Find attachment and its ticket
            var attachment = await _context.TicketAttachments
                .Include(a => a.Ticket)
                .FirstOrDefaultAsync(a =>
                    a.AttachmentId == attachmentId &&
                    a.Ticket.CompanyId == companyId);

            if (attachment == null)
                throw new KeyNotFoundException("Attachment not found.");

            var ticket = attachment.Ticket;

            // 2. Check permission
            bool hasAccess = role switch
            {
                "Employee" =>
                    ticket.CreatedByUserId == userId &&
                    attachment.UploadedByUserId == userId,

                "Technician" =>
                    ticket.AssignedAgentId == userId &&
                    attachment.UploadedByUserId == userId,

                "CompanyAdmin" => true,

                _ => false
            };

            if (!hasAccess)
                throw new UnauthorizedAccessException(
                    "You are not allowed to delete this attachment.");

            // 3. Get physical file path
            string folderPath = Path.Combine(
                _environment.ContentRootPath,
                "App_Data",
                "TicketAttachments");

            string fullPath = Path.Combine(
                folderPath,
                attachment.StoredFileName);

            // 4. Delete physical file
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            // 5. Delete database record
            _context.TicketAttachments.Remove(attachment);

            await _context.SaveChangesAsync();
        }
        private async Task<bool> IsValidFileSignatureAsync(
          IFormFile file,
           string extension)
        {
            byte[] header = new byte[8];

            using var stream = file.OpenReadStream();

            int bytesRead = await stream.ReadAsync(header.AsMemory(0, 8));

            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".png" =>
                    bytesRead >= 8 &&
                    header.SequenceEqual(new byte[]
                    {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
                    }),

                ".pdf" =>
                    bytesRead >= 5 &&
                    header[0] == 0x25 &&
                    header[1] == 0x50 &&
                    header[2] == 0x44 &&
                    header[3] == 0x46 &&
                    header[4] == 0x2D,

                _ => false
            };
        }
    }
}