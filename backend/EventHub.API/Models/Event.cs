using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventHub.API.Models;

/// <summary>
/// Event entity created and managed by an Event Organiser or Super Admin.
/// </summary>
public class Event
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    [Required]
    [MaxLength(200)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Venue { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Max capacity must be greater than zero.")]
    public int MaxCapacity { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Available seats cannot be negative.")]
    public int AvailableSeats { get; set; }

    [Required]
    public EventStatus Status { get; set; } = EventStatus.Draft;

    [Required]
    public string OrganiserId { get; set; } = string.Empty;
    public ApplicationUser Organiser { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAt { get; set; }

    [MaxLength(500)]
    public string? CancellationReason { get; set; }

    // Navigation collections
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Waitlist> WaitlistEntries { get; set; } = new List<Waitlist>();
}
