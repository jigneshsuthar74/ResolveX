using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ResolveX.DTOs.Notification;
using ResolveX.Services;

namespace ResolveX.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "CompanyAdmin,HR,Employee,Technician")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService notificationService;

        public NotificationController(INotificationService notificationService)
        {
            this.notificationService = notificationService;
        }

        // Get logged-in user's ID from JWT.
        private bool TryGetUserId(out int userId)
        {
            userId = 0;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            return userIdClaim != null &&
                   int.TryParse(userIdClaim.Value, out userId);
        }


        // Get only logged-in user's notifications.
        [HttpGet]
        public async Task<IActionResult> GetUserNotifications()
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized("Invalid user information.");
            }

            var notifications =
                await notificationService.GetUserNotificationsAsync(userId);

            return Ok(notifications);
        }

        // Mark logged-in user's notification as read.
        [HttpPut("{notificationId:long}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(
            long notificationId)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized("Invalid user information.");
            }

            var result =
                await notificationService.MarkNotificationAsReadAsync(
                    notificationId, userId);

            if (!result)
            {
                return NotFound("Notification not found.");
            }

            return Ok("Notification marked as read successfully.");
        }
    }
}