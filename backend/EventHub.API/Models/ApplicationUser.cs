using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EventHub.API.Models;

/// <summary>
/// Custom application user extending ASP.NET Core Identity.
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Waitlist> WaitlistEntries { get; set; } = new List<Waitlist>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
