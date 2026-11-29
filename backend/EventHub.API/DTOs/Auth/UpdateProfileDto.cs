using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Auth;

/// <summary>
/// Data Transfer Object for updating the authenticated user's profile.
/// </summary>
public class UpdateProfileDto
{
    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    public string FullName { get; set; } = string.Empty;
}
