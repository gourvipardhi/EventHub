
namespace EventHub.API.DTOs.Events;

public class EventResponseDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Venue { get; set; } = string.Empty;

    public int MaxCapacity { get; set; }

    public int AvailableSeats { get; set; }

    public string Status { get; set; } = string.Empty;

    public string OrganiserId { get; set; } = string.Empty;

    public string OrganiserName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }
}
