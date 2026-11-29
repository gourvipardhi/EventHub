
using System.Security.Claims;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Participant,Organiser,SuperAdmin")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(
        INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    // GET: api/notifications
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var notifications = await _notificationService
            .GetMyNotificationsAsync(UserId);

        return Ok(notifications);
    }

    // GET: api/notifications/unread-count
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var count = await _notificationService
            .GetUnreadCountAsync(UserId);

        return Ok(new
        {
            unreadCount = count
        });
    }

    // PATCH: api/notifications/5/read
    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        bool updated = await _notificationService
            .MarkAsReadAsync(id, UserId);

        if (!updated)
        {
            return NotFound(new
            {
                message = "Notification not found."
            });
        }

        return Ok(new
        {
            message = "Notification marked as read."
        });
    }

    // PATCH: api/notifications/read-all
    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        int updatedCount = await _notificationService
            .MarkAllAsReadAsync(UserId);

        return Ok(new
        {
            message = "All notifications marked as read.",
            updatedCount
        });
    }
}
