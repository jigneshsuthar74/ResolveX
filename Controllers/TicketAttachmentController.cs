using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResolveX.Services;
using System.Security.Claims;

namespace ResolveX.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketAttachmentController : ControllerBase
    {
        private readonly ITicketAttachmentService _attachmentService;

        public TicketAttachmentController(
            ITicketAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        [HttpPost("{ticketId}/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAttachment(
            int ticketId,
            IFormFile file)
        {
            // Get company ID from JWT
            var companyClaim = User.FindFirst("CompanyId")?.Value;

            // Get user ID from JWT
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Get role from JWT
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(companyClaim, out int companyId) ||
                !int.TryParse(userClaim, out int userId) ||
                string.IsNullOrEmpty(role))
            {
                return Unauthorized("Invalid user information.");
            }

            try
            {
                var result = await _attachmentService.UploadAttachmentAsync(
                    ticketId,
                    companyId,
                    userId,
                    role,
                    file);

                return Ok(new
                {
                    message = "Attachment uploaded successfully.",
                    data = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
        }

        [HttpGet("{ticketId}")]
        public async Task<IActionResult> GetTicketAttachments(int ticketId)
        {
            // Get user information from JWT
            var companyClaim = User.FindFirst("CompanyId")?.Value;
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(companyClaim, out int companyId) ||
                !int.TryParse(userClaim, out int userId) ||
                string.IsNullOrEmpty(role))
            {
                return Unauthorized("Invalid user information.");
            }

            try
            {
                var result = await _attachmentService.GetTicketAttachmentsAsync(
                    ticketId,
                    companyId,
                    userId,
                    role);

                return Ok(new
                {
                    message = "Attachments retrieved successfully.",
                    data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
        }
        [HttpGet("{attachmentId}/download")]
        public async Task<IActionResult> DownloadAttachment(long attachmentId)
        {
            // Get user information from JWT
            var companyClaim = User.FindFirst("CompanyId")?.Value;
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(companyClaim, out int companyId) ||
                !int.TryParse(userClaim, out int userId) ||
                string.IsNullOrEmpty(role))
            {
                return Unauthorized("Invalid user information.");
            }

            try
            {
                var result = await _attachmentService.DownloadAttachmentAsync(
                    attachmentId,
                    companyId,
                    userId,
                    role);

                return File(
                    result.FileBytes,
                    result.ContentType,
                    result.FileName);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (FileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpDelete("{attachmentId}")]
        public async Task<IActionResult> DeleteAttachment(long attachmentId)
        {
            // Get user information from JWT
            var companyClaim = User.FindFirst("CompanyId")?.Value;
            var userClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!int.TryParse(companyClaim, out int companyId) ||
                !int.TryParse(userClaim, out int userId) ||
                string.IsNullOrEmpty(role))
            {
                return Unauthorized("Invalid user information.");
            }

            try
            {
                await _attachmentService.DeleteAttachmentAsync(
                    attachmentId,
                    companyId,
                    userId,
                    role);

                return Ok(new
                {
                    message = "Attachment deleted successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
        }
    } 
}