
using System.Security.Claims;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Organiser")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? string.Empty;

    private string Role =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? string.Empty;

    // GET: api/reports/events
    [HttpGet("events")]
    public async Task<IActionResult> GetEventReports()
    {
        if (string.IsNullOrWhiteSpace(UserId))
            return Unauthorized();

        try
        {
            var reports = await _reportService
                .GetEventReportsAsync(UserId, Role);

            return Ok(reports);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/reports/events/5
    [HttpGet("events/{eventId:int}")]
    public async Task<IActionResult> GetEventReport(int eventId)
    {
        if (string.IsNullOrWhiteSpace(UserId))
            return Unauthorized();

        try
        {
            var report = await _reportService
                .GetEventReportAsync(
                    eventId, UserId, Role);

            if (report == null)
            {
                return NotFound(new
                {
                    message = "Event not found or unavailable."
                });
            }

            return Ok(report);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    // GET: api/reports/events/5/participants
    [HttpGet("events/{eventId:int}/participants")]
    public async Task<IActionResult> GetParticipantReport(
        int eventId)
    {
        if (string.IsNullOrWhiteSpace(UserId))
            return Unauthorized();

        try
        {
            var report = await _reportService
                .GetParticipantReportAsync(
                    eventId, UserId, Role);

            return Ok(report);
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
