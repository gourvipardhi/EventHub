
using EventHub.API.Data;
using EventHub.API.DTOs.Reports;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class ReportService : IReportService
{
    private readonly EventHubDbContext _context;

    public ReportService(EventHubDbContext context)
    {
        _context = context;
    }

    // Restrict event reports according to user role
    private IQueryable<Event> GetAccessibleEvents(
        string userId,
        string role)
    {
        var query = _context.Events.AsNoTracking();

        return role switch
        {
            "SuperAdmin" => query,

            "Organiser" => query.Where(
                e => e.OrganiserId == userId),

            _ => throw new UnauthorizedAccessException(
                "You cannot access event reports.")
        };
    }

    // Convert event data into report DTO
    internal static EventReportDto MapEventReport(
        Event eventEntity)
    {
        int confirmedBookings = eventEntity.Bookings.Count(
            b => b.Status == BookingStatus.Confirmed);

        int cancelledBookings = eventEntity.Bookings.Count(
            b => b.Status == BookingStatus.Cancelled);

        int waitlistedBookings = eventEntity.Bookings.Count(
            b => b.Status == BookingStatus.Waitlisted);

        // Count actual recorded attendance
        int totalAttendance = eventEntity.Bookings.Count(
            b => b.AttendedAt.HasValue);

        // Include confirmed and previously attended bookings
        int eligibleBookings = eventEntity.Bookings.Count(
            b => b.Status == BookingStatus.Confirmed ||
                 b.AttendedAt.HasValue);

        // Calculate occupancy percentage
        decimal occupancyPercentage =
            eventEntity.MaxCapacity > 0
                ? Math.Round(
                    (decimal)confirmedBookings /
                    eventEntity.MaxCapacity * 100, 2)
                : 0;

        // Calculate actual attendance percentage
        decimal attendancePercentage =
            eligibleBookings > 0
                ? Math.Round(
                    (decimal)totalAttendance /
                    eligibleBookings * 100, 2)
                : 0;

        return new EventReportDto
        {
            EventId = eventEntity.Id,

            EventTitle = eventEntity.Title,

            CategoryName = eventEntity.Category.Name,

            OrganiserName = eventEntity.Organiser.FullName,

            StartDateTime = DateTime.SpecifyKind(
                eventEntity.StartDateTime,
                DateTimeKind.Utc),

            EndDateTime = DateTime.SpecifyKind(
                eventEntity.EndDateTime,
                DateTimeKind.Utc),

            Status = eventEntity.Status.ToString(),

            Location = eventEntity.Location,

            MaxCapacity = eventEntity.MaxCapacity,

            AvailableSeats = eventEntity.AvailableSeats,

            TotalBookings = eventEntity.Bookings.Count,

            ConfirmedBookings = confirmedBookings,

            CancelledBookings = cancelledBookings,

            WaitlistedBookings = waitlistedBookings,

            TotalAttendance = totalAttendance,

            OccupancyPercentage = occupancyPercentage,

            AttendancePercentage = attendancePercentage
        };
    }

    // Get all accessible event reports
    public async Task<IEnumerable<EventReportDto>>
        GetEventReportsAsync(
            string userId,
            string role)
    {
        var events = await GetAccessibleEvents(userId, role)
            .Include(e => e.Category)
            .Include(e => e.Organiser)
            .Include(e => e.Bookings)
            .OrderByDescending(e => e.StartDateTime)
            .ToListAsync();

        return events
            .Select(MapEventReport)
            .ToList();
    }

    // Get a specific event report
    public async Task<EventReportDto?> GetEventReportAsync(
        int eventId,
        string userId,
        string role)
    {
        var eventEntity = await GetAccessibleEvents(userId, role)
            .Include(e => e.Category)
            .Include(e => e.Organiser)
            .Include(e => e.Bookings)
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
            return null;

        return MapEventReport(eventEntity);
    }

    // Get participant booking and attendance report
    public async Task<IEnumerable<ParticipantReportDto>>
        GetParticipantReportAsync(
            int eventId,
            string userId,
            string role)
    {
        var eventExists = await GetAccessibleEvents(userId, role)
            .AnyAsync(e => e.Id == eventId);

        if (!eventExists)
        {
            throw new KeyNotFoundException(
                "Event not found or unavailable.");
        }

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Event)
            .Where(b =>
                b.EventId == eventId &&
                (role == "SuperAdmin" ||
                 b.Event.OrganiserId == userId))
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return bookings.Select(b =>
            new ParticipantReportDto
            {
                BookingId = b.Id,

                EventId = b.EventId,

                EventTitle = b.Event.Title,

                ParticipantId = b.UserId,

                ParticipantName = b.User.FullName,

                Email = b.User.Email ?? string.Empty,

                TicketCode =
                    b.Status == BookingStatus.Confirmed
                        ? b.TicketCode
                        : string.Empty,

                BookingDate = DateTime.SpecifyKind(
                    b.BookingDate,
                    DateTimeKind.Utc),

                BookingStatus = b.Status.ToString(),

                // Actual attendance status
                IsAttended = b.AttendedAt.HasValue,

                // Actual attendance timestamp
                AttendedAt = b.AttendedAt.HasValue
                    ? DateTime.SpecifyKind(
                        b.AttendedAt.Value,
                        DateTimeKind.Utc)
                    : null
            })
            .ToList();
    }
}
