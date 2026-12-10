using Microsoft.EntityFrameworkCore;
using ResolveX.Data;
using ResolveX.DTOs.Notification;
using ResolveX.Models;

namespace ResolveX.Services
{   
    public class NotificationService:INotificationService
    {
        private readonly ResolveXDbContext context;
        public NotificationService(ResolveXDbContext context)
        {
            this.context = context;
        }
        public async Task<bool> CreateNotificationAsync(CreateNotificationRequest request)
        {
            var userExists = await context.Users.AnyAsync(u=>u.UserId == request.UserId);

            if (!userExists)
            {
                return false;
            }

            if (request.TicketId.HasValue)
            {
                var ticketExists = await context.Tickets.AnyAsync(t => t.TicketId == request.TicketId);

                if (!ticketExists)
                {
                    return false;
                }
            }


            var notification = new Notification
            {
                UserId = request.UserId,
                TicketId = request.TicketId,
                Message = request.Message,
                NotificationType = request.NotificationType,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            context.Notifications.Add(notification);

            await context.SaveChangesAsync();

            return true;

        }

        public async Task<List<NotificationResponse>> GetUserNotificationsAsync(int userId)
        {
            var notification = await context.Notifications.Where(n => n.UserId == userId).Select(n => new NotificationResponse
            {
                NotificationId = n.NotificationId,
                UserId = n.UserId,
                TicketId = n.TicketId,
                Message = n.Message,
                NotificationType = n.NotificationType,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                ReadAt = n.ReadAt

            }).OrderByDescending(n=>n.CreatedAt).ToListAsync();

            return notification;
        }

        public async Task<bool> MarkNotificationAsReadAsync(
     long notificationId,
     int userId)
        {
            var notification = await context.Notifications
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId &&
                    n.UserId == userId);

            if (notification == null)
            {
                return false;
            }

            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await context.SaveChangesAsync();

            return true;
        }

    }
}
