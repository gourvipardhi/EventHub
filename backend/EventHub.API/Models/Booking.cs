
using System.ComponentModel.DataAnnotations;

namespace EventHub.API.Models;

/// <summary>
/// Participant ticket reservation for an event.
/// </summary>
public class Booking
{
    public int Id { get; set; }

    [Required]
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string TicketCode { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    [Required]
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    public DateTime? CancelledAt { get; set; }

    [MaxLength(500)]
    public string? CancellationReason { get; set; }

    // Prevent duplicate automatic event reminders
    public DateTime? ReminderSentAt { get; set; }

    // Record actual participant attendance
    public DateTime? AttendedAt { get; set; }
}
