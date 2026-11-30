
using System.Reflection;
using EventHub.API.Controllers;
using EventHub.API.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EventHub.Tests;

public class AuthenticationTests
{
    [Fact]
    public void Register_ShouldAllowAnonymousAccess()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.Register));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void Login_ShouldAllowAnonymousAccess()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.Login));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void GetProfile_ShouldRequireAuthorization()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.GetProfile));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public void UpdateProfile_ShouldRequireAuthorization()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.UpdateProfile));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public void ChangePassword_ShouldRequireAuthorization()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.ChangePassword));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AuthorizeAttribute>());
    }

    [Fact]
    public void ForgotPassword_ShouldAllowAnonymousAccess()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.ForgotPassword));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void ResetPassword_ShouldAllowAnonymousAccess()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.ResetPassword));

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void Register_ShouldUseHttpPost()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.Register));

        Assert.NotNull(method);

        var attribute =
            method.GetCustomAttribute<HttpPostAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("register", attribute.Template);
    }

    [Fact]
    public void Login_ShouldUseHttpPost()
    {
        var method = typeof(AuthController)
            .GetMethod(nameof(AuthController.Login));

        Assert.NotNull(method);

        var attribute =
            method.GetCustomAttribute<HttpPostAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("login", attribute.Template);
    }

    [Fact]
    public void RegisterDto_ShouldNotAcceptRole()
    {
        var property = typeof(RegisterDto)
            .GetProperty(
                "Role",
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.IgnoreCase);

        Assert.Null(property);
    }
}
