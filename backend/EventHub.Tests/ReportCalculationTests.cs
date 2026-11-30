
using EventHub.API.Models;
using EventHub.API.Services.Implementations;
using Xunit;

namespace EventHub.Tests;

public class ReportCalculationTests
{
    private static Event CreateEvent(int capacity = 10)
    {
        return new Event
        {
            Id = 1,
            Title = "Technology Workshop",
            Description = "Test event",
            CategoryId = 1,
            Category = new Category
            {
                Id = 1,
                Name = "Workshop"
            },
            OrganiserId = "organiser-001",
            Organiser = new ApplicationUser
            {
                Id = "organiser-001",
                FullName = "Test Organiser"
            },
            Location = "Bhopal",
            Venue = "Conference Hall",
            MaxCapacity = capacity,
            AvailableSeats = capacity,
            Status = EventStatus.Published,
            StartDateTime = new DateTime(2027, 1, 10, 10, 0, 0),
            EndDateTime = new DateTime(2027, 1, 10, 12, 0, 0)
        };
    }

    private static void AddBooking(
        Event eventEntity,
        BookingStatus status,
        bool attended = false)
    {
        eventEntity.Bookings.Add(new Booking
        {
            EventId = eventEntity.Id,
            UserId = Guid.NewGuid().ToString(),
            TicketCode = Guid.NewGuid().ToString(),
            Status = status,
            BookingDate = DateTime.UtcNow,
            AttendedAt = attended
                ? new DateTime(2027, 1, 10, 10, 30, 0, DateTimeKind.Utc)
                : null
        });
    }

    [Fact]
    public void EmptyEvent_ReturnsZeroOccupancy()
    {
        var eventEntity = CreateEvent();

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(0m, report.OccupancyPercentage);
        Assert.Equal(0, report.TotalBookings);
    }

    [Fact]
    public void HalfBookedEvent_ReturnsFiftyPercentOccupancy()
    {
        var eventEntity = CreateEvent(10);

        for (int i = 0; i < 5; i++)
        {
            AddBooking(eventEntity, BookingStatus.Confirmed);
        }

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(50m, report.OccupancyPercentage);
        Assert.Equal(5, report.ConfirmedBookings);
    }

    [Fact]
    public void FullyBookedEvent_ReturnsHundredPercentOccupancy()
    {
        var eventEntity = CreateEvent(3);

        for (int i = 0; i < 3; i++)
        {
            AddBooking(eventEntity, BookingStatus.Confirmed);
        }

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(100m, report.OccupancyPercentage);
    }

    [Fact]
    public void ZeroCapacity_ReturnsZeroOccupancy()
    {
        var eventEntity = CreateEvent(0);

        AddBooking(eventEntity, BookingStatus.Confirmed);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(0m, report.OccupancyPercentage);
    }

    [Fact]
    public void CancelledBooking_IsExcludedFromOccupancy()
    {
        var eventEntity = CreateEvent(10);

        AddBooking(eventEntity, BookingStatus.Confirmed);
        AddBooking(eventEntity, BookingStatus.Cancelled);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(10m, report.OccupancyPercentage);
        Assert.Equal(1, report.CancelledBookings);
        Assert.Equal(2, report.TotalBookings);
    }

    [Fact]
    public void WaitlistedBooking_IsExcludedFromOccupancy()
    {
        var eventEntity = CreateEvent(10);

        AddBooking(eventEntity, BookingStatus.Confirmed);
        AddBooking(eventEntity, BookingStatus.Waitlisted);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(10m, report.OccupancyPercentage);
        Assert.Equal(1, report.WaitlistedBookings);
    }

    [Fact]
    public void AttendancePercentage_IsCalculatedCorrectly()
    {
        var eventEntity = CreateEvent();

        AddBooking(eventEntity, BookingStatus.Confirmed, true);
        AddBooking(eventEntity, BookingStatus.Confirmed, false);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(1, report.TotalAttendance);
        Assert.Equal(50m, report.AttendancePercentage);
    }

    [Fact]
    public void PreviouslyAttendedCancelledBooking_PreservesAttendance()
    {
        var eventEntity = CreateEvent();

        AddBooking(eventEntity, BookingStatus.Cancelled, true);
        AddBooking(eventEntity, BookingStatus.Confirmed, false);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(1, report.TotalAttendance);
        Assert.Equal(50m, report.AttendancePercentage);
        Assert.Equal(1, report.CancelledBookings);
    }

    [Fact]
    public void NoEligibleBookings_ReturnsZeroAttendancePercentage()
    {
        var eventEntity = CreateEvent();

        AddBooking(eventEntity, BookingStatus.Cancelled);
        AddBooking(eventEntity, BookingStatus.Waitlisted);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(0m, report.AttendancePercentage);
        Assert.Equal(0, report.TotalAttendance);
    }

    [Fact]
    public void OccupancyPercentage_IsRoundedToTwoDecimalPlaces()
    {
        var eventEntity = CreateEvent(3);

        AddBooking(eventEntity, BookingStatus.Confirmed);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(33.33m, report.OccupancyPercentage);
    }

    [Fact]
    public void AttendancePercentage_IsRoundedToTwoDecimalPlaces()
    {
        var eventEntity = CreateEvent();

        AddBooking(eventEntity, BookingStatus.Confirmed, true);
        AddBooking(eventEntity, BookingStatus.Confirmed);
        AddBooking(eventEntity, BookingStatus.Confirmed);

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(33.33m, report.AttendancePercentage);
    }

    [Fact]
    public void ReportDates_AreReturnedAsUtc()
    {
        var eventEntity = CreateEvent();

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(DateTimeKind.Utc, report.StartDateTime.Kind);
        Assert.Equal(DateTimeKind.Utc, report.EndDateTime.Kind);
    }

    [Fact]
    public void Report_MapsEventDetailsCorrectly()
    {
        var eventEntity = CreateEvent();

        var report = ReportService.MapEventReport(eventEntity);

        Assert.Equal(1, report.EventId);
        Assert.Equal("Technology Workshop", report.EventTitle);
        Assert.Equal("Workshop", report.CategoryName);
        Assert.Equal("Test Organiser", report.OrganiserName);
        Assert.Equal("Published", report.Status);
        Assert.Equal("Bhopal", report.Location);
        Assert.Equal(10, report.MaxCapacity);
        Assert.Equal(10, report.AvailableSeats);
    }
}
