
using System.Security.Claims;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Organiser")]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public AttendanceController(
        IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    private string Role =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? string.Empty;

    // PATCH: api/attendance/bookings/5/mark
    [HttpPatch("bookings/{bookingId:int}/mark")]
    public async Task<IActionResult> MarkAttendance(
        int bookingId)
    {
        if (string.IsNullOrWhiteSpace(UserId) ||
            string.IsNullOrWhiteSpace(Role))
        {
            return Unauthorized();
        }

        if (bookingId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid booking ID."
            });
        }

        try
        {
            var attendance = await _attendanceService
                .MarkAttendanceAsync(
                    bookingId, UserId, Role);

            return Ok(attendance);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // GET: api/attendance/events/5
    [HttpGet("events/{eventId:int}")]
    public async Task<IActionResult> GetEventAttendance(
        int eventId)
    {
        if (string.IsNullOrWhiteSpace(UserId) ||
            string.IsNullOrWhiteSpace(Role))
        {
            return Unauthorized();
        }

        if (eventId <= 0)
        {
            return BadRequest(new
            {
                message = "Invalid event ID."
            });
        }

        try
        {
            var attendance = await _attendanceService
                .GetEventAttendanceAsync(
                    eventId, UserId, Role);

            return Ok(attendance);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
