using EventHub.API.DTOs.Auth;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace EventHub.API.Services.Implementations;

/// <summary>
/// Handles all authentication, profile, and password operations.
/// Uses ASP.NET Core Identity for password hashing and token generation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;
    private readonly IEmailService _emailService;

    // Allowed roles that can be held by any registered user
    private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        "SuperAdmin", "Organiser", "Participant"
    };

    public AuthService(
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService,
    ILogger<AuthService> logger,
    IEmailService emailService)
{
    _userManager = userManager;
    _tokenService = tokenService;
    _logger = logger;
    _emailService = emailService;
}

    // ─── Register ────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Check for duplicate email
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("An account with this email address already exists.");

        // Create new user — role is ALWAYS Participant regardless of request
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FullName = dto.FullName.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var createResult = await _userManager.CreateAsync(user, dto.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Registration failed: {errors}");
        }

        // Always assign Participant — no role override allowed from request body
        var roleResult = await _userManager.AddToRoleAsync(
    user, "Participant");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                "Registration failed. Unable to assign Participant role.");
        }

        _logger.LogInformation("New user registered: {Email} with role Participant.", user.Email);

        var (token, expiresAt) = _tokenService.GenerateJwtToken(user, "Participant");

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email!,
            FullName = user.FullName,
            Role = "Participant",
            ExpiresAt = expiresAt
        };
    }

    // ─── Login ───────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        // Reject inactive accounts
        if (!user.IsActive)
            throw new UnauthorizedAccessException("Your account has been deactivated. Please contact the administrator.");

        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordValid)
            throw new UnauthorizedAccessException("Invalid email or password.");

        // Get the user's primary role
        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault();

if (roles.Count != 1 ||
    role == null ||
    !AllowedRoles.Contains(role))
{
    throw new UnauthorizedAccessException(
        "Invalid account role. Please contact the administrator.");
}

        _logger.LogInformation("User logged in: {Email} with role {Role}.", user.Email, role);

        var (token, expiresAt) = _tokenService.GenerateJwtToken(user, role);

        return new AuthResponseDto
        {
            Token = token,
            Email = user.Email!,
            FullName = user.FullName,
            Role = role,
            ExpiresAt = expiresAt
        };
    }

    // ─── Profile ─────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<UserProfileDto> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var roles = await _userManager.GetRolesAsync(user);

        return new UserProfileDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "Participant",
            CreatedAt = DateTime.SpecifyKind(user.CreatedAt, DateTimeKind.Utc),
            IsActive = user.IsActive
        };
    }

    /// <inheritdoc/>
    public async Task UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FullName = dto.FullName.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Profile update failed: {errors}");
        }
    }

    // ─── Password Management ─────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Password change failed: {errors}");
        }

        _logger.LogInformation("User {Email} changed their password.", user.Email);
    }

    /// <inheritdoc/>

public async Task<string> ForgotPasswordAsync(
    ForgotPasswordDto dto)
{
    var user = await _userManager.FindByEmailAsync(dto.Email);

    if (user == null || !user.IsActive)
    {
        return string.Empty;
    }

    var token = await _userManager
        .GeneratePasswordResetTokenAsync(user);

    var safeToken = System.Net.WebUtility.HtmlEncode(token);

    var htmlBody = $"""
        <div style="font-family:Arial,sans-serif;
                    max-width:600px;margin:auto;
                    border:1px solid #dddddd;
                    border-radius:12px;overflow:hidden;">

            <div style="background:#4338ca;color:white;
                        padding:25px;text-align:center;">
                <h1>EventHub</h1>
                <p>Discover. Connect. Experience.</p>
            </div>

            <div style="padding:30px;color:#333333;">
                <h2>Password Reset Request</h2>

                <p>Hello,</p>

                <p>We received a request to reset your
                   EventHub account password.</p>

                <p>Use the following secure token to
                   reset your password:</p>

                <div style="background:#f3f4f6;
                            padding:15px;
                            border-radius:8px;
                            overflow-wrap:anywhere;">
                    {safeToken}
                </div>

                <p>If you did not request a password reset,
                   you can safely ignore this email.</p>

                <p>Never share this token with anyone.</p>

                <p>Regards,<br>EventHub Team</p>
            </div>

            <div style="background:#f3f4f6;
                        padding:15px;text-align:center;">
                EventHub | XYZ Events Pvt Ltd
            </div>
        </div>
        """;

    try
    {
        await _emailService.SendEmailAsync(
            user.Email!,
            "EventHub - Password Reset Request",
            htmlBody);

        _logger.LogInformation(
            "Password reset email sent.");
    }
    catch (Exception)
    {
        _logger.LogError(
            "Password reset email delivery failed.");
    }

    return string.Empty;
}




    /// <inheritdoc/>
    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new InvalidOperationException("Invalid password reset request.");

        var result = await _userManager.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Password reset failed: {errors}");
        }

        _logger.LogInformation("User {Email} successfully reset their password.", user.Email);
    }
}
