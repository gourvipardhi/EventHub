using EventHub.API.DTOs.Auth;

namespace EventHub.API.Services.Interfaces;

/// <summary>
/// Defines all authentication and user profile operations.
/// </summary>
public interface IAuthService
{
    /// <summary>Registers a new user. Always assigns the Participant role.</summary>
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    /// <summary>Logs in with email and password. Returns a JWT on success.</summary>
    Task<AuthResponseDto> LoginAsync(LoginDto dto);

    /// <summary>Returns the full profile of the specified authenticated user.</summary>
    Task<UserProfileDto> GetProfileAsync(string userId);

    /// <summary>Updates the full name of the specified authenticated user.</summary>
    Task UpdateProfileAsync(string userId, UpdateProfileDto dto);

    /// <summary>Changes the password of the authenticated user using the current password.</summary>
    Task ChangePasswordAsync(string userId, ChangePasswordDto dto);

    /// <summary>
    /// Generates a password reset token.
    /// In local development the token is returned directly in the response (documented clearly).
    /// In production, this token would be emailed to the user.
    /// </summary>
    Task<string> ForgotPasswordAsync(ForgotPasswordDto dto);

    /// <summary>Resets the user's password using the token from ForgotPasswordAsync.</summary>
    Task ResetPasswordAsync(ResetPasswordDto dto);
}
