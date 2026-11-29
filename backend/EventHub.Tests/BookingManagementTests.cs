
using System.ComponentModel.DataAnnotations;
using EventHub.API.DTOs.Bookings;
using EventHub.API.Models;

namespace EventHub.Tests;

public class BookingManagementTests
{
    private static bool IsValid(object model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            model, context, results, true);
    }

    [Fact]
    public void CreateBooking_ValidEventId_IsValid()
    {
        var dto = new CreateBookingDto
        {
            EventId = 1
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void CreateBooking_ZeroEventId_IsInvalid()
    {
        var dto = new CreateBookingDto
        {
            EventId = 0
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateBooking_NegativeEventId_IsInvalid()
    {
        var dto = new CreateBookingDto
        {
            EventId = -1
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelBooking_ValidReason_IsValid()
    {
        var dto = new CancelBookingDto
        {
            CancellationReason = "Personal reasons"
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void CancelBooking_EmptyReason_IsInvalid()
    {
        var dto = new CancelBookingDto
        {
            CancellationReason = string.Empty
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelBooking_WhitespaceReason_IsInvalid()
    {
        var dto = new CancelBookingDto
        {
            CancellationReason = "   "
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelBooking_LongReason_IsInvalid()
    {
        var dto = new CancelBookingDto
        {
            CancellationReason = new string('A', 501)
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelBooking_MaximumLengthReason_IsValid()
    {
        var dto = new CancelBookingDto
        {
            CancellationReason = new string('A', 500)
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void Booking_DefaultStatus_IsConfirmed()
    {
        var booking = new Booking();

        Assert.Equal(
            BookingStatus.Confirmed,
            booking.Status);
    }

    [Fact]
    public void Waitlist_DefaultStatus_IsActive()
    {
        var waitlist = new Waitlist();

        Assert.Equal(
            WaitlistStatus.Active,
            waitlist.Status);
    }
}
