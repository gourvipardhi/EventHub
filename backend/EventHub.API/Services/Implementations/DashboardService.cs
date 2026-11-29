
using EventHub.API.Data;
using EventHub.API.DTOs.Dashboard;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class DashboardService : IDashboardService
{
    private readonly EventHubDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(
        EventHubDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Return dashboard statistics according to user role
    public async Task<DashboardStatsDto> GetDashboardStatsAsync(
        string userId,
        string role)
    {
        return role switch
        {
            "SuperAdmin" => await GetAdminStatsAsync(userId),

            "Organiser" => await GetOrganiserStatsAsync(userId),

            "Participant" => await GetParticipantStatsAsync(userId),

            _ => throw new UnauthorizedAccessException(
                "Invalid dashboard access.")
        };
    }

    // SuperAdmin dashboard
    private async Task<DashboardStatsDto> GetAdminStatsAsync(
        string userId)
    {
        var now = DateTime.UtcNow;

        var organisers = await _userManager
            .GetUsersInRoleAsync("Organiser");

        var participants = await _userManager
            .GetUsersInRoleAsync("Participant");

        return new DashboardStatsDto
        {
            Role = "SuperAdmin",

            TotalUsers = await _context.Users.CountAsync(),

            ActiveUsers = await _context.Users
                .CountAsync(u => u.IsActive),

            TotalOrganisers = organisers.Count,

            TotalParticipants = participants.Count,

            TotalEvents = await _context.Events.CountAsync(),

            PublishedEvents = await _context.Events
                .CountAsync(e =>
                    e.Status == EventStatus.Published),

            DraftEvents = await _context.Events
                .CountAsync(e =>
                    e.Status == EventStatus.Draft),

            CancelledEvents = await _context.Events
                .CountAsync(e =>
                    e.Status == EventStatus.Cancelled),

            CompletedEvents = await _context.Events
                .CountAsync(e =>
                    e.Status == EventStatus.Completed),

            UpcomingEvents = await _context.Events
                .CountAsync(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now),

            TotalBookings = await _context.Bookings
                .CountAsync(),

            ConfirmedBookings = await _context.Bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Confirmed),

            CancelledBookings = await _context.Bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Cancelled),

            WaitlistedBookings = await _context.Bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Waitlisted),

            TotalCapacity = await _context.Events
                .Where(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now)
                .SumAsync(e => e.MaxCapacity),

            AvailableSeats = await _context.Events
                .Where(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now)
                .SumAsync(e => e.AvailableSeats),

            // Actual attendance across all events
            TotalAttendance = await _context.Bookings
                .CountAsync(b => b.AttendedAt.HasValue),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n =>
                    n.UserId == userId &&
                    !n.IsRead)
        };
    }

    // Organiser dashboard
    private async Task<DashboardStatsDto> GetOrganiserStatsAsync(
        string userId)
    {
        var now = DateTime.UtcNow;

        var events = _context.Events
            .AsNoTracking()
            .Where(e => e.OrganiserId == userId);

        var bookings = _context.Bookings
            .AsNoTracking()
            .Where(b => b.Event.OrganiserId == userId);

        return new DashboardStatsDto
        {
            Role = "Organiser",

            TotalEvents = await events.CountAsync(),

            PublishedEvents = await events
                .CountAsync(e =>
                    e.Status == EventStatus.Published),

            DraftEvents = await events
                .CountAsync(e =>
                    e.Status == EventStatus.Draft),

            CancelledEvents = await events
                .CountAsync(e =>
                    e.Status == EventStatus.Cancelled),

            CompletedEvents = await events
                .CountAsync(e =>
                    e.Status == EventStatus.Completed),

            UpcomingEvents = await events
                .CountAsync(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now),

            TotalBookings = await bookings.CountAsync(),

            ConfirmedBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Confirmed),

            CancelledBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Cancelled),

            WaitlistedBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Waitlisted),

            TotalCapacity = await events
                .Where(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now)
                .SumAsync(e => e.MaxCapacity),

            AvailableSeats = await events
                .Where(e =>
                    e.Status == EventStatus.Published &&
                    e.StartDateTime > now)
                .SumAsync(e => e.AvailableSeats),

            // Actual attendance for organiser's own events
            TotalAttendance = await bookings
                .CountAsync(b => b.AttendedAt.HasValue),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n =>
                    n.UserId == userId &&
                    !n.IsRead)
        };
    }

    // Participant dashboard
    private async Task<DashboardStatsDto> GetParticipantStatsAsync(
        string userId)
    {
        var now = DateTime.UtcNow;

        var bookings = _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId);

        return new DashboardStatsDto
        {
            Role = "Participant",

            TotalBookings = await bookings.CountAsync(),

            ConfirmedBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Confirmed),

            CancelledBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Cancelled),

            WaitlistedBookings = await bookings
                .CountAsync(b =>
                    b.Status == BookingStatus.Waitlisted),

            UpcomingEvents = await bookings
                .Where(b =>
                    b.Status == BookingStatus.Confirmed &&
                    b.Event.Status == EventStatus.Published &&
                    b.Event.StartDateTime > now)
                .Select(b => b.EventId)
                .Distinct()
                .CountAsync(),

            // Number of distinct events actually attended
            TotalAttendance = await bookings
                .Where(b => b.AttendedAt.HasValue)
                .Select(b => b.EventId)
                .Distinct()
                .CountAsync(),

            UnreadNotifications = await _context.Notifications
                .CountAsync(n =>
                    n.UserId == userId &&
                    !n.IsRead)
        };
    }
}
