namespace EventHub.API.DTOs.Auth;

/// <summary>
/// Returned after successful registration or login.
/// Contains the JWT access token and basic user info.
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
