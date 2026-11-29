
namespace EventHub.API.DTOs.Attendance;

public class AttendanceResponseDto
{
    public int BookingId { get; set; }

    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string ParticipantId { get; set; } = string.Empty;

    public string ParticipantName { get; set; } = string.Empty;

    public string TicketCode { get; set; } = string.Empty;

    public bool IsAttended { get; set; }

    public DateTime? AttendedAt { get; set; }
}
