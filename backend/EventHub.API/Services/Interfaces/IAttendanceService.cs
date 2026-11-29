
using EventHub.API.DTOs.Attendance;

namespace EventHub.API.Services.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceResponseDto> MarkAttendanceAsync(
        int bookingId,
        string userId,
        string role);

    Task<IEnumerable<AttendanceResponseDto>> GetEventAttendanceAsync(
        int eventId,
        string userId,
        string role);
}
