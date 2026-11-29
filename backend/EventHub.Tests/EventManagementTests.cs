
using System.ComponentModel.DataAnnotations;
using EventHub.API.DTOs.Events;
using EventHub.API.Models;

namespace EventHub.Tests;

public class EventManagementTests
{
    private static CreateEventDto ValidEvent()
    {
        return new CreateEventDto
        {
            Title = "Technology Conference",
            Description = "A technology learning event.",
            CategoryId = 1,
            StartDateTime = DateTime.UtcNow.AddDays(5),
            EndDateTime = DateTime.UtcNow.AddDays(5).AddHours(3),
            Location = "Bhopal",
            Venue = "Conference Hall",
            MaxCapacity = 100
        };
    }

    private static bool IsValid(object model)
    {
        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();

        return Validator.TryValidateObject(
            model, context, results, true);
    }

    [Fact]
    public void CreateEvent_ValidData_PassesValidation()
    {
        var dto = ValidEvent();

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void CreateEvent_EmptyTitle_FailsValidation()
    {
        var dto = ValidEvent();
        dto.Title = "";

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvent_ZeroCapacity_FailsValidation()
    {
        var dto = ValidEvent();
        dto.MaxCapacity = 0;

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvent_InvalidCategoryId_FailsValidation()
    {
        var dto = ValidEvent();
        dto.CategoryId = 0;

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvent_LongTitle_FailsValidation()
    {
        var dto = ValidEvent();
        dto.Title = new string('A', 201);

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CreateEvent_EmptyVenue_FailsValidation()
    {
        var dto = ValidEvent();
        dto.Venue = "";

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelEvent_ValidReason_PassesValidation()
    {
        var dto = new CancelEventDto
        {
            CancellationReason = "Venue unavailable."
        };

        Assert.True(IsValid(dto));
    }

    [Fact]
    public void CancelEvent_EmptyReason_FailsValidation()
    {
        var dto = new CancelEventDto
        {
            CancellationReason = ""
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void CancelEvent_LongReason_FailsValidation()
    {
        var dto = new CancelEventDto
        {
            CancellationReason = new string('A', 501)
        };

        Assert.False(IsValid(dto));
    }

    [Fact]
    public void NewEvent_DefaultStatus_IsDraft()
    {
        var newEvent = new Event();

        Assert.Equal(EventStatus.Draft, newEvent.Status);
    }
}
