using ResolveX.DTOs.Notification;

namespace ResolveX.Services
{
    public interface INotificationService
    {
        Task<bool> CreateNotificationAsync(CreateNotificationRequest request);

        Task<List<NotificationResponse>> GetUserNotificationsAsync(int userId);

        Task<bool> MarkNotificationAsReadAsync(long notificationId, int userId);
    }
}