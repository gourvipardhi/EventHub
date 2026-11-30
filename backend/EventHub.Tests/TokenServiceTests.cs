
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EventHub.API.Models;
using EventHub.API.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace EventHub.Tests;

public class TokenServiceTests
{
    // Random test-only signing key.
    private static readonly string TestKey =
        Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

    private static IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:Key"] = TestKey,
                    ["Jwt:Issuer"] = "EventHubTest",
                    ["Jwt:Audience"] = "EventHubTestUsers",
                    ["Jwt:ExpirationHours"] = "1"
                })
            .Build();
    }

    private static ApplicationUser CreateUser()
    {
        return new ApplicationUser
        {
            Id = "test-user-001",
            FullName = "Test Participant",
            Email = "participant@example.com",
            UserName = "participant@example.com",
            IsActive = true,
            SecurityStamp = "test-security-stamp"
        };
    }

    private static TokenService CreateService()
    {
        return new TokenService(CreateConfiguration());
    }

    [Fact]
    public void GenerateJwtToken_ShouldReturnToken()
    {
        var service = CreateService();

        var result = service.GenerateJwtToken(
            CreateUser(), "Participant");

        Assert.False(
            string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public void GenerateJwtToken_ShouldContainUserId()
    {
        var service = CreateService();
        var user = CreateUser();

        var result = service.GenerateJwtToken(
            user, "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(token.Claims, c =>
            c.Type == JwtRegisteredClaimNames.Sub &&
            c.Value == user.Id);
    }

    [Fact]
    public void GenerateJwtToken_ShouldContainEmail()
    {
        var service = CreateService();
        var user = CreateUser();

        var result = service.GenerateJwtToken(
            user, "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(token.Claims, c =>
            c.Type == JwtRegisteredClaimNames.Email &&
            c.Value == user.Email);
    }

    [Theory]
    [InlineData("Participant")]
    [InlineData("Organiser")]
    [InlineData("SuperAdmin")]
    public void GenerateJwtToken_ShouldContainCorrectRole(
        string role)
    {
        var service = CreateService();

        var result = service.GenerateJwtToken(
            CreateUser(), role);

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(token.Claims, c =>
            c.Type == ClaimTypes.Role &&
            c.Value == role);
    }

    [Fact]
    public void GenerateJwtToken_ShouldContainFullName()
    {
        var service = CreateService();
        var user = CreateUser();

        var result = service.GenerateJwtToken(
            user, "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(token.Claims, c =>
            c.Type == "fullName" &&
            c.Value == user.FullName);
    }

    [Fact]
    public void GenerateJwtToken_ShouldHaveCorrectIssuer()
    {
        var service = CreateService();

        var result = service.GenerateJwtToken(
            CreateUser(), "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Equal("EventHubTest", token.Issuer);
    }

    [Fact]
    public void GenerateJwtToken_ShouldHaveCorrectAudience()
    {
        var service = CreateService();

        var result = service.GenerateJwtToken(
            CreateUser(), "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Contains(
            "EventHubTestUsers", token.Audiences);
    }

    [Fact]
    public void GenerateJwtToken_ShouldExpireAfterOneHour()
    {
        var service = CreateService();

        var before = DateTime.UtcNow.AddHours(1);

        var result = service.GenerateJwtToken(
            CreateUser(), "Participant");

        var after = DateTime.UtcNow.AddHours(1);

        Assert.InRange(result.ExpiresAt, before, after);
    }

    [Fact]
    public void GenerateJwtToken_ShouldHashSecurityStamp()
    {
        var service = CreateService();
        var user = CreateUser();

        var result = service.GenerateJwtToken(
            user, "Participant");

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        var expectedHash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(
                    user.SecurityStamp!)));

        Assert.Contains(token.Claims, c =>
            c.Type == "security_stamp" &&
            c.Value == expectedHash);

        Assert.DoesNotContain(token.Claims, c =>
            c.Value == user.SecurityStamp);
    }

    [Fact]
    public void GenerateJwtToken_ShouldCreateUniqueTokenIds()
    {
        var service = CreateService();
        var user = CreateUser();

        var first = service.GenerateJwtToken(
            user, "Participant");

        var second = service.GenerateJwtToken(
            user, "Participant");

        var handler = new JwtSecurityTokenHandler();

        var firstToken = handler.ReadJwtToken(first.Token);
        var secondToken = handler.ReadJwtToken(second.Token);

        Assert.NotEqual(firstToken.Id, secondToken.Id);
    }

    [Fact]
    public void GenerateJwtToken_MissingKey_ShouldThrow()
    {
        var configuration =
            new ConfigurationBuilder().Build();

        var service = new TokenService(configuration);

        Assert.Throws<InvalidOperationException>(() =>
            service.GenerateJwtToken(
                CreateUser(), "Participant"));
    }

    [Fact]
    public void GenerateJwtToken_MissingStamp_ShouldThrow()
    {
        var service = CreateService();
        var user = CreateUser();

        user.SecurityStamp = null;

        Assert.Throws<InvalidOperationException>(() =>
            service.GenerateJwtToken(
                user, "Participant"));
    }

    [Fact]
    public void GenerateJwtToken_ShouldPassSignatureValidation()
    {
        var service = CreateService();

        var result = service.GenerateJwtToken(
            CreateUser(), "Participant");

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "EventHubTest",

            ValidateAudience = true,
            ValidAudience = "EventHubTestUsers",

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(TestKey)),

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            ClockSkew = TimeSpan.Zero
        };

        var principal = new JwtSecurityTokenHandler()
            .ValidateToken(
                result.Token,
                parameters,
                out var validatedToken);

        Assert.NotNull(validatedToken);

        Assert.True(
            principal.Identity?.IsAuthenticated == true);
    }
}
