
using EventHub.API.DTOs.Reports;

namespace EventHub.API.Services.Interfaces;

public interface IReportService
{
    Task<IEnumerable<EventReportDto>> GetEventReportsAsync(
        string userId,
        string role);

    Task<EventReportDto?> GetEventReportAsync(
        int eventId,
        string userId,
        string role);

    Task<IEnumerable<ParticipantReportDto>> GetParticipantReportAsync(
        int eventId,
        string userId,
        string role);
}
