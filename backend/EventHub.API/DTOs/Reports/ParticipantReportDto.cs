
namespace EventHub.API.DTOs.Reports;

public class ParticipantReportDto
{
    public int BookingId { get; set; }

    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string ParticipantId { get; set; } = string.Empty;

    public string ParticipantName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string TicketCode { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; }

    public string BookingStatus { get; set; } = string.Empty;

    public bool IsAttended { get; set; }

    public DateTime? AttendedAt { get; set; }
}
