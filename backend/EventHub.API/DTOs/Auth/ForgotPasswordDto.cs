using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Auth;

/// <summary>
/// Data Transfer Object for requesting a password reset token.
/// </summary>
public class ForgotPasswordDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}
