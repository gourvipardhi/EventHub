
using System.Security.Claims;
using EventHub.API.DTOs.Bookings;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    private string UserRole =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? string.Empty;

    // POST: api/bookings
    [HttpPost]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingDto dto)
    {
        try
        {
            var booking = await _bookingService
                .CreateBookingAsync(dto, UserId);

            return CreatedAtAction(
                nameof(GetBookingById),
                new { id = booking.Id },
                booking);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/bookings/5
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Participant,Organiser,SuperAdmin")]
    public async Task<IActionResult> GetBookingById(int id)
    {
        try
        {
            var booking = await _bookingService
                .GetBookingByIdAsync(id, UserId, UserRole);

            if (booking == null)
            {
                return NotFound(new
                {
                    message = "Booking not found."
                });
            }

            return Ok(booking);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/bookings/my-bookings
    [HttpGet("my-bookings")]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> GetMyBookings()
    {
        var bookings = await _bookingService
            .GetMyBookingsAsync(UserId);

        return Ok(bookings);
    }

    // GET: api/bookings/event/5
    [HttpGet("event/{eventId:int}")]
    [Authorize(Roles = "Organiser,SuperAdmin")]
    public async Task<IActionResult> GetEventBookings(
        int eventId)
    {
        try
        {
            var bookings = await _bookingService
                .GetEventBookingsAsync(
                    eventId, UserId, UserRole);

            return Ok(bookings);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // PATCH: api/bookings/5/cancel
    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = "Participant")]
    public async Task<IActionResult> CancelBooking(
        int id,
        [FromBody] CancelBookingDto dto)
    {
        try
        {
            bool cancelled = await _bookingService
                .CancelBookingAsync(id, dto, UserId);

            if (!cancelled)
            {
                return NotFound(new
                {
                    message = "Booking not found."
                });
            }

            return Ok(new
            {
                message = "Booking cancelled successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
