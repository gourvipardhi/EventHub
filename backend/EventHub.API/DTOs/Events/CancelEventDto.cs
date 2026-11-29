
using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Events;

public class CancelEventDto
{
    [Required(ErrorMessage = "Cancellation reason is required.")]
    [MaxLength(500)]
    public string CancellationReason { get; set; } = string.Empty;
}
