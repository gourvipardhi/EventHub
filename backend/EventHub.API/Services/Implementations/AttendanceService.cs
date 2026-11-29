
using System.Data;
using EventHub.API.Data;
using EventHub.API.DTOs.Attendance;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class AttendanceService : IAttendanceService
{
    private readonly EventHubDbContext _context;

    public AttendanceService(EventHubDbContext context)
    {
        _context = context;
    }

    // Check whether the user can manage the event
    private static bool CanManage(
        Event eventEntity,
        string userId,
        string role)
    {
        return role == "SuperAdmin" ||
               (role == "Organiser" &&
                eventEntity.OrganiserId == userId);
    }

    // Convert booking into attendance response
    private static AttendanceResponseDto MapAttendance(
        Booking booking)
    {
        return new AttendanceResponseDto
        {
            BookingId = booking.Id,

            EventId = booking.EventId,

            EventTitle = booking.Event.Title,

            ParticipantId = booking.UserId,

            ParticipantName = booking.User.FullName,

            TicketCode = booking.TicketCode,

            IsAttended = booking.AttendedAt.HasValue,

            AttendedAt = booking.AttendedAt.HasValue
                ? DateTime.SpecifyKind(
                    booking.AttendedAt.Value,
                    DateTimeKind.Utc)
                : null
        };
    }

    // Mark participant attendance
    public async Task<AttendanceResponseDto> MarkAttendanceAsync(
        int bookingId,
        string userId,
        string role)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var booking = await _context.Bookings
            .Include(b => b.Event)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
        {
            throw new KeyNotFoundException(
                "Booking not found.");
        }

        if (!CanManage(booking.Event, userId, role))
        {
            throw new UnauthorizedAccessException(
                "You cannot manage this event.");
        }

        if (booking.Status != BookingStatus.Confirmed)
        {
            throw new InvalidOperationException(
                "Only confirmed bookings are eligible for attendance.");
        }

        // Return existing attendance without changing timestamp
        if (booking.AttendedAt.HasValue)
        {
            await transaction.CommitAsync();

            return MapAttendance(booking);
        }

        if (booking.Event.Status != EventStatus.Published)
        {
            throw new InvalidOperationException(
                "Attendance is allowed only for published events.");
        }

        var now = DateTime.UtcNow;

        if (now < booking.Event.StartDateTime)
        {
            throw new InvalidOperationException(
                "Attendance cannot be marked before the event starts.");
        }

        if (now > booking.Event.EndDateTime)
        {
            throw new InvalidOperationException(
                "Attendance cannot be marked after the event ends.");
        }

        booking.AttendedAt = now;

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return MapAttendance(booking);
    }

    // Get attendance records for an event
    public async Task<IEnumerable<AttendanceResponseDto>>
        GetEventAttendanceAsync(
            int eventId,
            string userId,
            string role)
    {
        var eventEntity = await _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
        {
            throw new KeyNotFoundException(
                "Event not found.");
        }

        if (!CanManage(eventEntity, userId, role))
        {
            throw new UnauthorizedAccessException(
                "You cannot access this event's attendance.");
        }

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
            .Include(b => b.User)
            .Where(b =>
                b.EventId == eventId &&
                (role == "SuperAdmin" ||
                 b.Event.OrganiserId == userId) &&
                (b.Status == BookingStatus.Confirmed ||
                 b.AttendedAt.HasValue))
            .OrderBy(b => b.User.FullName)
            .ToListAsync();

        return bookings
            .Select(MapAttendance)
            .ToList();
    }
}
