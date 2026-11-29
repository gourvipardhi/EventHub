
namespace EventHub.API.DTOs.Bookings;

public class WaitlistResponseDto
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public DateTime EventStartDateTime { get; set; }

    public DateTime JoinedAt { get; set; }

    public int PriorityPosition { get; set; }

    public string Status { get; set; } = string.Empty;
}
