
using System.Data;
using EventHub.API.Data;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.BackgroundServices;

public class EventReminderService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EventReminderService> _logger;

    public EventReminderService(
        IServiceScopeFactory scopeFactory,
        ILogger<EventReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    // Run automatically while the application is active
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Event reminder service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessRemindersAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    "Event reminder processing failed. Error type: {ErrorType}",
                    ex.GetType().Name);
            }

            try
            {
                // Check upcoming events every 15 minutes
                await Task.Delay(
                    TimeSpan.FromMinutes(15),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Event reminder service stopped.");
    }

    // Find confirmed bookings for upcoming events
    private async Task ProcessRemindersAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<EventHubDbContext>();

        var now = DateTime.UtcNow;
        var reminderWindow = now.AddHours(24);

        var bookingIds = await context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.Status == BookingStatus.Confirmed &&
                b.ReminderSentAt == null &&
                b.User.IsActive &&
                b.Event.Status == EventStatus.Published &&
                b.Event.StartDateTime > now &&
                b.Event.StartDateTime <= reminderWindow)
            .Select(b => b.Id)
            .ToListAsync(cancellationToken);

        foreach (var bookingId in bookingIds)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await SendReminderAsync(
                    bookingId,
                    cancellationToken);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "Reminder failed for booking {BookingId}. Error type: {ErrorType}",
                    bookingId,
                    ex.GetType().Name);
            }
        }
    }

    // Create notification and send reminder email
    private async Task SendReminderAsync(
        int bookingId,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<EventHubDbContext>();

        var notificationService = scope.ServiceProvider
            .GetRequiredService<INotificationService>();

        string userId;
        string title;
        string message;

        // Save reminder timestamp and notification together
        await using (var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken))
        {
            var booking = await context.Bookings
                .Include(b => b.Event)
                .Include(b => b.User)
                .FirstOrDefaultAsync(
                    b => b.Id == bookingId,
                    cancellationToken);

            var now = DateTime.UtcNow;

            // Recheck eligibility to prevent duplicate reminders
            if (booking == null ||
                booking.ReminderSentAt.HasValue ||
                booking.Status != BookingStatus.Confirmed ||
                !booking.User.IsActive ||
                booking.Event.Status != EventStatus.Published ||
                booking.Event.StartDateTime <= now ||
                booking.Event.StartDateTime > now.AddHours(24))
            {
                return;
            }

            userId = booking.UserId;
            title = "Upcoming Event Reminder";

            var eventStart = DateTime.SpecifyKind(
                booking.Event.StartDateTime,
                DateTimeKind.Utc);

            message =
                $"Reminder: Your event '{booking.Event.Title}' " +
                $"starts on {eventStart:dd MMM yyyy, hh:mm tt} UTC. " +
                $"Venue: {booking.Event.Venue}. " +
                $"Location: {booking.Event.Location}. " +
                $"Ticket code: {booking.TicketCode}. " +
                "We look forward to seeing you!";

            // Prevent duplicate reminder notifications
            booking.ReminderSentAt = now;

            await notificationService.CreateNotificationAsync(
                userId,
                title,
                message,
                NotificationType.Reminder);

            await context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);
        }

        // Send email only after successful database commit
        await notificationService.SendEmailNotificationAsync(
            userId,
            title,
            message);

        _logger.LogInformation(
            "Reminder notification processed for booking {BookingId}.",
            bookingId);
    }
}
