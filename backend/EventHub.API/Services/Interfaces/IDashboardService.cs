
using EventHub.API.DTOs.Dashboard;

namespace EventHub.API.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(
        string userId,
        string role);
}
