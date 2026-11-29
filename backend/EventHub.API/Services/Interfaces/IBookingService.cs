
using EventHub.API.DTOs.Bookings;

namespace EventHub.API.Services.Interfaces;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(
        CreateBookingDto dto,
        string userId);

    Task<BookingResponseDto?> GetBookingByIdAsync(
        int bookingId,
        string userId,
        string role);

    Task<IEnumerable<BookingResponseDto>> GetMyBookingsAsync(
        string userId);

    Task<IEnumerable<BookingResponseDto>> GetEventBookingsAsync(
        int eventId,
        string userId,
        string role);

    Task<bool> CancelBookingAsync(
        int bookingId,
        CancelBookingDto dto,
        string userId);

    Task<IEnumerable<WaitlistResponseDto>> GetMyWaitlistAsync(
        string userId);

    Task<bool> CancelWaitlistAsync(
        int waitlistId,
        string userId);
}
