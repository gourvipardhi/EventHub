
using System.Security.Claims;
using EventHub.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Organiser,Participant")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(
        IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET: api/dashboard/stats
    [HttpGet("stats")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        var role = User.FindFirstValue(
            ClaimTypes.Role);

        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(role))
        {
            return Unauthorized();
        }

        try
        {
            var stats = await _dashboardService
                .GetDashboardStatsAsync(userId, role);

            return Ok(stats);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }
}
