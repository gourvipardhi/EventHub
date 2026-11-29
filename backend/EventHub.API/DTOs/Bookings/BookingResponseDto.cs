
namespace EventHub.API.DTOs.Bookings;

public class BookingResponseDto
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public string EventTitle { get; set; } = string.Empty;

    public string TicketCode { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; }

    public DateTime EventStartDateTime { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Venue { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public int? WaitlistPosition { get; set; }
}
