
using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Bookings;

public class CancelBookingDto
{
    [Required(ErrorMessage = "Cancellation reason is required.")]
    [StringLength(500,
        ErrorMessage = "Cancellation reason cannot exceed 500 characters.")]
    public string CancellationReason { get; set; } = string.Empty;
}
