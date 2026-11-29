
using EventHub.API.DTOs.Events;

namespace EventHub.API.Services.Interfaces;

public interface IEventService
{
    Task<EventResponseDto> CreateEventAsync(
        CreateEventDto dto, string organiserId);

    Task<EventResponseDto?> GetEventByIdAsync(
        int eventId, string userId, string role);

    Task<IEnumerable<EventResponseDto>> GetPublishedEventsAsync(
        string? search,
        int? categoryId,
        string? location,
        int page = 1,
        int pageSize = 10);

    Task<IEnumerable<EventResponseDto>> GetOrganiserEventsAsync(
        string organiserId);

    Task<IEnumerable<EventResponseDto>> GetAllEventsAsync();

    Task<EventResponseDto?> UpdateEventAsync(
        int eventId,
        UpdateEventDto dto,
        string userId,
        string role);

    Task<bool> PublishEventAsync(
        int eventId,
        string userId,
        string role);

    Task<bool> CancelEventAsync(
        int eventId,
        CancelEventDto dto,
        string userId,
        string role);
}
