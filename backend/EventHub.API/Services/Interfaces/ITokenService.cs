using EventHub.API.Models;

namespace EventHub.API.Services.Interfaces;

/// <summary>
/// Generates JWT access tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Generates a signed JWT token for the given user and role.
    /// </summary>
    /// <param name="user">The authenticated ApplicationUser.</param>
    /// <param name="role">The user's primary role (SuperAdmin, Organiser, Participant).</param>
    /// <returns>A signed JWT string and its expiration time.</returns>
    (string Token, DateTime ExpiresAt) GenerateJwtToken(ApplicationUser user, string role);
}
