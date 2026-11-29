
namespace EventHub.API.DTOs.Reports;

public class EventReportDto
{
    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string OrganiserName { get; set; } = string.Empty;

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public int MaxCapacity { get; set; }

    public int AvailableSeats { get; set; }

    public int TotalBookings { get; set; }

    public int ConfirmedBookings { get; set; }

    public int CancelledBookings { get; set; }

    public int WaitlistedBookings { get; set; }

    public int TotalAttendance { get; set; }

    public decimal OccupancyPercentage { get; set; }

    public decimal AttendancePercentage { get; set; }
}
