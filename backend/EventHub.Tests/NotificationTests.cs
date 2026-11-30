
using System.ComponentModel.DataAnnotations;
using EventHub.API.Models;
using EventHub.API.DTOs.Notifications;
using EventHub.API.Services.Implementations;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EventHub.Tests;

public class NotificationTests
{
    private static Notification CreateValidNotification()
    {
        return new Notification
        {
            UserId = "test-user-001",
            Title = "Booking Confirmed",
            Message = "Your booking has been confirmed.",
            Type = NotificationType.BookingConfirmation
        };
    }

    private static bool IsValid(Notification notification)
    {
        var context = new ValidationContext(notification);

        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            notification,
            context,
            results,
            validateAllProperties: true);
    }

    // Invalid inputs are rejected before database access.
    private static NotificationService CreateValidationService()
    {
        return new NotificationService(
            null!,
            null!,
            NullLogger<NotificationService>.Instance);
    }

    [Fact]
    public void NewNotification_ShouldBeUnread()
    {
        var notification = new Notification();

        Assert.False(notification.IsRead);
    }

    [Fact]
    public void NewNotification_ShouldUseUtcTime()
    {
        var before = DateTime.UtcNow;

        var notification = new Notification();

        var after = DateTime.UtcNow;

        Assert.Equal(
            DateTimeKind.Utc,
            notification.CreatedAt.Kind);

        Assert.InRange(
            notification.CreatedAt,
            before,
            after);
    }

    [Fact]
    public void NewNotification_ShouldHaveDefaultType()
    {
        var notification = new Notification();

        Assert.Equal(
            NotificationType.BookingConfirmation,
            notification.Type);
    }

    [Fact]
    public void ValidNotification_ShouldPassValidation()
    {
        var notification = CreateValidNotification();

        Assert.True(IsValid(notification));
    }

    [Fact]
    public void NotificationResponse_ShouldBeUnreadByDefault()
    {
        var response = new NotificationResponseDto();

        Assert.False(response.IsRead);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateNotification_EmptyUserId_ShouldThrow(
        string userId)
    {
        var service = CreateValidationService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                userId,
                "Booking Confirmed",
                "Your booking is confirmed.",
                NotificationType.BookingConfirmation));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateNotification_EmptyTitle_ShouldThrow(
        string title)
    {
        var service = CreateValidationService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                "test-user-001",
                title,
                "Your booking is confirmed.",
                NotificationType.BookingConfirmation));
    }

    [Fact]
    public async Task CreateNotification_LongTitle_ShouldThrow()
    {
        var service = CreateValidationService();

        var title = new string('A', 151);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                "test-user-001",
                title,
                "Your booking is confirmed.",
                NotificationType.BookingConfirmation));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateNotification_EmptyMessage_ShouldThrow(
        string message)
    {
        var service = CreateValidationService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                "test-user-001",
                "Booking Confirmed",
                message,
                NotificationType.BookingConfirmation));
    }

    [Fact]
    public async Task CreateNotification_LongMessage_ShouldThrow()
    {
        var service = CreateValidationService();

        var message = new string('A', 1001);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                "test-user-001",
                "Booking Confirmed",
                message,
                NotificationType.BookingConfirmation));
    }

    [Fact]
    public async Task CreateNotification_InvalidType_ShouldThrow()
    {
        var service = CreateValidationService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateNotificationAsync(
                "test-user-001",
                "Booking Confirmed",
                "Your booking is confirmed.",
                (NotificationType)999));
    }

    [Fact]
    public void Notification_MaximumLengths_ShouldPassValidation()
    {
        var notification = CreateValidNotification();

        notification.Title = new string('A', 150);
        notification.Message = new string('B', 1000);

        Assert.True(IsValid(notification));
    }
}
