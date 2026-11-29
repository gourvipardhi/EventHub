
namespace EventHub.API.DTOs.Dashboard;

public class DashboardStatsDto
{
    public string Role { get; set; } = string.Empty;

    // User statistics
    public int TotalUsers { get; set; }

    public int ActiveUsers { get; set; }

    public int TotalOrganisers { get; set; }

    public int TotalParticipants { get; set; }

    // Event statistics
    public int TotalEvents { get; set; }

    public int PublishedEvents { get; set; }

    public int DraftEvents { get; set; }

    public int CancelledEvents { get; set; }

    public int CompletedEvents { get; set; }

    public int UpcomingEvents { get; set; }

    // Booking statistics
    public int TotalBookings { get; set; }

    public int ConfirmedBookings { get; set; }

    public int CancelledBookings { get; set; }

    public int WaitlistedBookings { get; set; }

    // Capacity statistics
    public int TotalCapacity { get; set; }

    public int AvailableSeats { get; set; }

    // Attendance statistics
    public int TotalAttendance { get; set; }

    // Notification statistics
    public int UnreadNotifications { get; set; }
}
