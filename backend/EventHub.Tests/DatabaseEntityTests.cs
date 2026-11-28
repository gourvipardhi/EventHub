using EventHub.API.Models;
using Xunit;

namespace EventHub.Tests;

public class DatabaseEntityTests
{
    [Fact]
    public void Event_DefaultValues_AreCorrect()
    {
        var ev = new Event();

        Assert.Equal(EventStatus.Draft, ev.Status);
        Assert.Equal(0, ev.AvailableSeats);
        Assert.Equal(0, ev.MaxCapacity);
        Assert.NotNull(ev.Bookings);
        Assert.NotNull(ev.WaitlistEntries);
        Assert.True(ev.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Booking_DefaultValues_AreCorrect()
    {
        var booking = new Booking();

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.True(booking.BookingDate <= DateTime.UtcNow);
        Assert.Null(booking.CancelledAt);
        Assert.Null(booking.CancellationReason);
    }

    [Fact]
    public void Waitlist_DefaultValues_AreCorrect()
    {
        var waitlist = new Waitlist();

        Assert.Equal(WaitlistStatus.Active, waitlist.Status);
        Assert.True(waitlist.JoinedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Notification_DefaultValues_AreCorrect()
    {
        var notification = new Notification();

        Assert.False(notification.IsRead);
        Assert.Equal(NotificationType.BookingConfirmation, notification.Type);
        Assert.True(notification.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void Category_DefaultValues_AreCorrect()
    {
        var category = new Category();

        Assert.True(category.IsActive);
        Assert.NotNull(category.Events);
        Assert.True(category.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public void ApplicationUser_DefaultValues_AreCorrect()
    {
        var user = new ApplicationUser();

        Assert.True(user.IsActive);
        Assert.NotNull(user.OrganizedEvents);
        Assert.NotNull(user.Bookings);
        Assert.NotNull(user.WaitlistEntries);
        Assert.NotNull(user.Notifications);
        Assert.True(user.CreatedAt <= DateTime.UtcNow);
    }
}
