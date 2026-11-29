
using System.Security.Claims;
using EventHub.API.DTOs.Events;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    private string UserRole =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? string.Empty;

    // Browse published events
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublishedEvents(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] string? location,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var events =
                await _eventService.GetPublishedEventsAsync(
                    search, categoryId, location,
                    page, pageSize);

            return Ok(events);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get event details
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEventById(int id)
    {
        var result = await _eventService.GetEventByIdAsync(
            id, UserId, UserRole);

        if (result == null)
            return NotFound(new { message = "Event not found." });

        return Ok(result);
    }

    // Create a new event
    [HttpPost]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> CreateEvent(
        [FromBody] CreateEventDto dto)
    {
        try
        {
            var result = await _eventService.CreateEventAsync(
                dto, UserId);

            return CreatedAtAction(
                nameof(GetEventById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // View own events
    [HttpGet("my-events")]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> GetMyEvents()
    {
        var events =
            await _eventService.GetOrganiserEventsAsync(UserId);

        return Ok(events);
    }

    // View all events
    [HttpGet("all")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetAllEvents()
    {
        var events = await _eventService.GetAllEventsAsync();

        return Ok(events);
    }

    // Update an event
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> UpdateEvent(
        int id, [FromBody] UpdateEventDto dto)
    {
        try
        {
            var result = await _eventService.UpdateEventAsync(
                id, dto, UserId, UserRole);

            if (result == null)
                return NotFound(new { message = "Event not found." });

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Publish an event
    [HttpPatch("{id:int}/publish")]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> PublishEvent(int id)
    {
        try
        {
            var result = await _eventService.PublishEventAsync(
                id, UserId, UserRole);

            if (!result)
                return NotFound(new { message = "Event not found." });

            return Ok(new
            {
                message = "Event published successfully."
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Cancel an event
    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> CancelEvent(
        int id, [FromBody] CancelEventDto dto)
    {
        try
        {
            var result = await _eventService.CancelEventAsync(
                id, dto, UserId, UserRole);

            if (!result)
                return NotFound(new { message = "Event not found." });

            return Ok(new
            {
                message = "Event cancelled successfully."
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
