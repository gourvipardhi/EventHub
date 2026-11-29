
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace EventHub.API.Services.Implementations;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiresAt) GenerateJwtToken(
        ApplicationUser user, string role)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT signing key is not configured.");

        var issuer = _configuration["Jwt:Issuer"]
            ?? "EventHub";

        var audience = _configuration["Jwt:Audience"]
            ?? "EventHubUsers";

        var expirationHours = int.TryParse(
            _configuration["Jwt:ExpirationHours"],
            out var hours) && hours > 0
            ? hours : 1;

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(key));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;
        var expiresAt = now.AddHours(expirationHours);

        var securityStamp = user.SecurityStamp
            ?? throw new InvalidOperationException(
                "User security stamp is missing.");

        var stampHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(securityStamp)));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),

            new Claim(JwtRegisteredClaimNames.Email,
                user.Email ?? string.Empty),

            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new Claim(JwtRegisteredClaimNames.Iat,
                new DateTimeOffset(now)
                    .ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),

            new Claim(ClaimTypes.NameIdentifier, user.Id),

            new Claim(ClaimTypes.Email,
                user.Email ?? string.Empty),

            new Claim(ClaimTypes.Role, role),

            new Claim("fullName",
                user.FullName ?? string.Empty),

            new Claim("security_stamp", stampHash)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return (
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt
        );
    }
}
