using System.Net;
using EventHub.API.Data;
using EventHub.API.DTOs.Notifications;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class NotificationService : INotificationService
{

    private readonly EventHubDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(
        EventHubDbContext context,
        IEmailService emailService,
        ILogger<NotificationService> logger)
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
    }


    // Convert notification entity to DTO
    private static NotificationResponseDto MapToDto(
        Notification notification)
    {
        return new NotificationResponseDto
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            Type = notification.Type.ToString(),
            IsRead = notification.IsRead,
            CreatedAt = DateTime.SpecifyKind(
                notification.CreatedAt,
                DateTimeKind.Utc)
        };
    }

    // Create a new notification
    public async Task CreateNotificationAsync(
        string userId,
        string title,
        string message,
        NotificationType type)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException(
                "User ID is required.");

        if (string.IsNullOrWhiteSpace(title) ||
            title.Length > 150)
        {
            throw new ArgumentException(
                "Notification title is invalid.");
        }

        if (string.IsNullOrWhiteSpace(message) ||
            message.Length > 1000)
        {
            throw new ArgumentException(
                "Notification message is invalid.");
        }

        if (!Enum.IsDefined(type))
            throw new ArgumentException(
                "Notification type is invalid.");

        bool userExists = await _context.Users
            .AnyAsync(u => u.Id == userId);

        if (!userExists)
            throw new KeyNotFoundException(
                "User not found.");

        var notification = new Notification
        {
            UserId = userId,
            Title = title.Trim(),
            Message = message.Trim(),
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
    }

    // Send email after the database transaction commits
    public async Task SendEmailNotificationAsync(
        string userId,
        string title,
        string message)
    {
        try
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Id == userId && u.IsActive);

            if (user == null ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            var safeTitle = WebUtility.HtmlEncode(title);
            var safeMessage = WebUtility.HtmlEncode(message);
            var safeName = WebUtility.HtmlEncode(user.FullName);

            var htmlBody = $@"
            <div style='font-family:Arial;padding:20px;'>
                <h2 style='color:#2563eb;'>EventHub</h2>
                <hr/>
                <h3>{safeTitle}</h3>
                <p>Hello {safeName},</p>
                <p>{safeMessage}</p>
                <hr/>
                <p>Regards,<br/>EventHub Team</p>
                <p>This is an automated notification.</p>
            </div>";

            await _emailService.SendEmailAsync(
                user.Email,
                title,
                htmlBody);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "Email notification failed for user {UserId}. Error type: {ErrorType}",
                userId,
                ex.GetType().Name);
        }
    }

    // Get personal notification history
    public async Task<IEnumerable<NotificationResponseDto>>
        GetMyNotificationsAsync(string userId)
    {
        var notifications = await _context.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ToListAsync();

        return notifications.Select(MapToDto).ToList();
    }

    // Get unread notification count
    public async Task<int> GetUnreadCountAsync(
        string userId)
    {
        return await _context.Notifications
            .CountAsync(n =>
                n.UserId == userId &&
                !n.IsRead);
    }

    // Mark one notification as read
    public async Task<bool> MarkAsReadAsync(
        int notificationId,
        string userId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n =>
                n.Id == notificationId &&
                n.UserId == userId);

        if (notification == null)
            return false;

        if (!notification.IsRead)
        {
            notification.IsRead = true;

            await _context.SaveChangesAsync();
        }

        return true;
    }

    // Mark all personal notifications as read
    public async Task<int> MarkAllAsReadAsync(
        string userId)
    {
        return await _context.Notifications
            .Where(n =>
                n.UserId == userId &&
                !n.IsRead)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    n => n.IsRead, true));
    }
}
