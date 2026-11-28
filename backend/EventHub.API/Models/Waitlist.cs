using System.ComponentModel.DataAnnotations;

namespace EventHub.API.Models;

/// <summary>
/// Waitlist queue entry when an event reaches maximum capacity.
/// </summary>
public class Waitlist
{
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public WaitlistStatus Status { get; set; } = WaitlistStatus.Active;

    [Required]
    public int PriorityPosition { get; set; }
}
