
using EventHub.API.DTOs.Notifications;
using EventHub.API.Models;

namespace EventHub.API.Services.Interfaces;

public interface INotificationService
{
    Task CreateNotificationAsync(
        string userId,
        string title,
        string message,
        NotificationType type);

    Task SendEmailNotificationAsync(
        string userId,
        string title,
        string message);

    Task<IEnumerable<NotificationResponseDto>>
        GetMyNotificationsAsync(string userId);

    Task<int> GetUnreadCountAsync(string userId);

    Task<bool> MarkAsReadAsync(
        int notificationId,
        string userId);

    Task<int> MarkAllAsReadAsync(string userId);
}
