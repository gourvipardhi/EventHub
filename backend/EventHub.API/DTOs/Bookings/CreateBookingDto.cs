
using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Bookings;

public class CreateBookingDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "A valid event ID is required.")]
    public int EventId { get; set; }
}
