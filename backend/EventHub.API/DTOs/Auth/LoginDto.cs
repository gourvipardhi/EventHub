using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Auth;

/// <summary>
/// Data Transfer Object for user login.
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
