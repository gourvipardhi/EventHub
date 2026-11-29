
using System.Security.Claims;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Participant")]
public class WaitlistController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public WaitlistController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    // GET: api/waitlist/my-waitlist
    [HttpGet("my-waitlist")]
    public async Task<IActionResult> GetMyWaitlist()
    {
        var waitlist = await _bookingService
            .GetMyWaitlistAsync(UserId);

        return Ok(waitlist);
    }

    // PATCH: api/waitlist/5/cancel
    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> CancelWaitlist(int id)
    {
        try
        {
            bool cancelled = await _bookingService
                .CancelWaitlistAsync(id, UserId);

            if (!cancelled)
            {
                return NotFound(new
                {
                    message = "Waitlist entry not found."
                });
            }

            return Ok(new
            {
                message = "Waitlist entry cancelled successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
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
