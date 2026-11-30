
using System.Reflection;
using EventHub.API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace EventHub.Tests;

public class AuthorizationTests
{
    // Helper to verify controller-level roles
    private static void AssertControllerRoles(
        Type controllerType,
        params string[] expectedRoles)
    {
        var attribute = controllerType
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribute);
        Assert.NotNull(attribute.Roles);

        var actualRoles = attribute.Roles
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(role => role.Trim())
            .OrderBy(role => role)
            .ToArray();

        Assert.Equal(
            expectedRoles.OrderBy(role => role).ToArray(),
            actualRoles);
    }

    // Helper to verify action-level roles
    private static void AssertActionRoles(
        Type controllerType,
        string methodName,
        params string[] expectedRoles)
    {
        var method = controllerType.GetMethod(methodName);

        Assert.NotNull(method);

        var attribute = method
            .GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attribute);
        Assert.NotNull(attribute.Roles);

        var actualRoles = attribute.Roles
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(role => role.Trim())
            .OrderBy(role => role)
            .ToArray();

        Assert.Equal(
            expectedRoles.OrderBy(role => role).ToArray(),
            actualRoles);
    }

    // Helper to verify public endpoints
    private static void AssertAnonymousAccess(
        Type controllerType,
        string methodName)
    {
        var method = controllerType.GetMethod(methodName);

        Assert.NotNull(method);

        Assert.NotNull(
            method.GetCustomAttribute<AllowAnonymousAttribute>());
    }

    [Fact]
    public void UsersController_ShouldAllowOnlySuperAdmin()
    {
        AssertControllerRoles(
            typeof(UsersController),
            "SuperAdmin");
    }

    [Fact]
    public void AttendanceController_ShouldAllowAdminAndOrganiser()
    {
        AssertControllerRoles(
            typeof(AttendanceController),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void ReportsController_ShouldAllowAdminAndOrganiser()
    {
        AssertControllerRoles(
            typeof(ReportsController),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void DashboardController_ShouldAllowAllRoles()
    {
        AssertControllerRoles(
            typeof(DashboardController),
            "SuperAdmin",
            "Organiser",
            "Participant");
    }

    [Fact]
    public void NotificationsController_ShouldAllowAllRoles()
    {
        AssertControllerRoles(
            typeof(NotificationsController),
            "SuperAdmin",
            "Organiser",
            "Participant");
    }

    [Fact]
    public void WaitlistController_ShouldAllowOnlyParticipant()
    {
        AssertControllerRoles(
            typeof(WaitlistController),
            "Participant");
    }

    [Fact]
    public void CreateEvent_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.CreateEvent),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void UpdateEvent_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.UpdateEvent),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void PublishEvent_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.PublishEvent),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void CancelEvent_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.CancelEvent),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void GetMyEvents_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.GetMyEvents),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void GetAllEvents_ShouldAllowOnlySuperAdmin()
    {
        AssertActionRoles(
            typeof(EventsController),
            nameof(EventsController.GetAllEvents),
            "SuperAdmin");
    }

    [Fact]
    public void GetPublishedEvents_ShouldAllowAnonymousAccess()
    {
        AssertAnonymousAccess(
            typeof(EventsController),
            nameof(EventsController.GetPublishedEvents));
    }

    [Fact]
    public void GetEventById_ShouldAllowAnonymousAccess()
    {
        AssertAnonymousAccess(
            typeof(EventsController),
            nameof(EventsController.GetEventById));
    }

    [Fact]
    public void CreateBooking_ShouldAllowOnlyParticipant()
    {
        AssertActionRoles(
            typeof(BookingsController),
            nameof(BookingsController.CreateBooking),
            "Participant");
    }

    [Fact]
    public void CancelBooking_ShouldAllowOnlyParticipant()
    {
        AssertActionRoles(
            typeof(BookingsController),
            nameof(BookingsController.CancelBooking),
            "Participant");
    }

    [Fact]
    public void GetMyBookings_ShouldAllowOnlyParticipant()
    {
        AssertActionRoles(
            typeof(BookingsController),
            nameof(BookingsController.GetMyBookings),
            "Participant");
    }

    [Fact]
    public void GetEventBookings_ShouldAllowAdminAndOrganiser()
    {
        AssertActionRoles(
            typeof(BookingsController),
            nameof(BookingsController.GetEventBookings),
            "SuperAdmin",
            "Organiser");
    }

    [Fact]
    public void GetBookingById_ShouldAllowAllRoles()
    {
        AssertActionRoles(
            typeof(BookingsController),
            nameof(BookingsController.GetBookingById),
            "SuperAdmin",
            "Organiser",
            "Participant");
    }

    [Fact]
    public void GetCategories_ShouldAllowAnonymousAccess()
    {
        AssertAnonymousAccess(
            typeof(CategoriesController),
            nameof(CategoriesController.GetCategories));
    }

    [Fact]
    public void GetCategoryById_ShouldAllowAnonymousAccess()
    {
        AssertAnonymousAccess(
            typeof(CategoriesController),
            nameof(CategoriesController.GetCategoryById));
    }
}
