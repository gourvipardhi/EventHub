
using System.Data;
using EventHub.API.Data;
using EventHub.API.DTOs.Bookings;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class BookingService : IBookingService
{
    private readonly EventHubDbContext _context;
    private readonly INotificationService _notificationService;

    public BookingService(
        EventHubDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // Generate unique ticket code
    private static string GenerateTicketCode()
    {
        return $"EH-{Guid.NewGuid():N}".ToUpperInvariant();
    }

    // Convert booking entity into response DTO
    private static BookingResponseDto MapBooking(
        Booking booking,
        int? waitlistPosition = null)
    {
        return new BookingResponseDto
        {
            Id = booking.Id,
            EventId = booking.EventId,
            EventTitle = booking.Event.Title,
            TicketCode = booking.Status == BookingStatus.Waitlisted
                ? string.Empty
                : booking.TicketCode,
            BookingDate = DateTime.SpecifyKind(
                booking.BookingDate, DateTimeKind.Utc),
            EventStartDateTime = DateTime.SpecifyKind(
                booking.Event.StartDateTime, DateTimeKind.Utc),
            Location = booking.Event.Location,
            Venue = booking.Event.Venue,
            Status = booking.Status.ToString(),
            CancelledAt = booking.CancelledAt.HasValue
                ? DateTime.SpecifyKind(
                    booking.CancelledAt.Value, DateTimeKind.Utc)
                : null,
            CancellationReason = booking.CancellationReason,
            WaitlistPosition = waitlistPosition
        };
    }

    // Convert waitlist entity into response DTO
    private static WaitlistResponseDto MapWaitlist(
        Waitlist waitlist)
    {
        return new WaitlistResponseDto
        {
            Id = waitlist.Id,
            EventId = waitlist.EventId,
            EventTitle = waitlist.Event.Title,
            EventStartDateTime = DateTime.SpecifyKind(
                waitlist.Event.StartDateTime, DateTimeKind.Utc),
            JoinedAt = DateTime.SpecifyKind(
                waitlist.JoinedAt, DateTimeKind.Utc),
            PriorityPosition = waitlist.PriorityPosition,
            Status = waitlist.Status.ToString()
        };
    }

    // Get current position in active waitlist
    private async Task<int?> GetWaitlistPositionAsync(
        int eventId,
        string userId)
    {
        var entry = await _context.Waitlists
            .FirstOrDefaultAsync(w =>
                w.EventId == eventId &&
                w.UserId == userId &&
                w.Status == WaitlistStatus.Active);

        if (entry == null)
            return null;

        return 1 + await _context.Waitlists.CountAsync(w =>
            w.EventId == eventId &&
            w.Status == WaitlistStatus.Active &&
            w.PriorityPosition < entry.PriorityPosition);
    }

    // Create booking or join waitlist
    public async Task<BookingResponseDto> CreateBookingAsync(
        CreateBookingDto dto,
        string userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var eventEntity = await _context.Events
            .FirstOrDefaultAsync(e => e.Id == dto.EventId);

        if (eventEntity == null)
            throw new KeyNotFoundException("Event not found.");

        if (eventEntity.Status != EventStatus.Published)
            throw new InvalidOperationException(
                "Only published events can be booked.");

        if (eventEntity.StartDateTime <= DateTime.UtcNow)
            throw new InvalidOperationException(
                "Booking is closed for this event.");

        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId && u.IsActive);

        if (user == null)
            throw new UnauthorizedAccessException(
                "User account is unavailable.");

        bool existingBooking = await _context.Bookings
            .AnyAsync(b =>
                b.EventId == dto.EventId &&
                b.UserId == userId &&
                (b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.Waitlisted));

        bool existingWaitlist = await _context.Waitlists
            .AnyAsync(w =>
                w.EventId == dto.EventId &&
                w.UserId == userId &&
                w.Status == WaitlistStatus.Active);

        if (existingBooking || existingWaitlist)
            throw new InvalidOperationException(
                "You already have an active booking or waitlist entry.");

        // Existing waitlisted participants get priority
        var promotionEmails =
            new List<(string UserId, string Message)>();

        await PromoteWaitlistAsync(
            eventEntity, promotionEmails);

        var booking = new Booking
        {
            EventId = dto.EventId,
            Event = eventEntity,
            UserId = userId,
            TicketCode = GenerateTicketCode(),
            BookingDate = DateTime.UtcNow
        };

        if (eventEntity.AvailableSeats > 0)
        {
            booking.Status = BookingStatus.Confirmed;
            eventEntity.AvailableSeats--;
        }
        else
        {
            booking.Status = BookingStatus.Waitlisted;

            int lastPosition = await _context.Waitlists
                .Where(w => w.EventId == dto.EventId)
                .MaxAsync(w => (int?)w.PriorityPosition) ?? 0;

            var waitlist = new Waitlist
            {
                EventId = dto.EventId,
                UserId = userId,
                JoinedAt = DateTime.UtcNow,
                Status = WaitlistStatus.Active,
                PriorityPosition = lastPosition + 1
            };

            _context.Waitlists.Add(waitlist);
        }

        _context.Bookings.Add(booking);

        await _context.SaveChangesAsync();

        // Create in-app booking confirmation
        if (booking.Status == BookingStatus.Confirmed)
        {
            await _notificationService.CreateNotificationAsync(
                userId,
                "Booking Confirmed",
                $"Your booking for '{eventEntity.Title}' has been confirmed. " +
                $"Your ticket code is {booking.TicketCode}.",
                NotificationType.BookingConfirmation);
        }

        int? position = booking.Status == BookingStatus.Waitlisted
            ? await GetWaitlistPositionAsync(dto.EventId, userId)
            : null;

        await transaction.CommitAsync();
        await transaction.DisposeAsync();

        // Send waitlist promotion emails after commit
        foreach (var email in promotionEmails)
        {
            await _notificationService.SendEmailNotificationAsync(
                email.UserId,
                "Waitlist Promotion",
                email.Message);
        }

        // Send confirmation email after successful booking
        if (booking.Status == BookingStatus.Confirmed)
        {
            await _notificationService.SendEmailNotificationAsync(
                userId,
                "Booking Confirmed",
                $"Your booking for '{eventEntity.Title}' has been confirmed. " +
                $"Your ticket code is {booking.TicketCode}.");
        }

        return MapBooking(booking, position);
    }

    // Get booking by ID
    public async Task<BookingResponseDto?> GetBookingByIdAsync(
        int bookingId,
        string userId,
        string role)
    {
        var booking = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            return null;

        bool hasAccess =
            role == "SuperAdmin" ||
            (role == "Participant" &&
             booking.UserId == userId) ||
            (role == "Organiser" &&
             booking.Event.OrganiserId == userId);

        if (!hasAccess)
            throw new UnauthorizedAccessException(
                "You cannot access this booking.");

        int? position = booking.Status == BookingStatus.Waitlisted
            ? await GetWaitlistPositionAsync(
                booking.EventId, booking.UserId)
            : null;

        return MapBooking(booking, position);
    }

    // Participant booking history
    public async Task<IEnumerable<BookingResponseDto>>
        GetMyBookingsAsync(string userId)
    {
        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        var result = new List<BookingResponseDto>();

        foreach (var booking in bookings)
        {
            int? position =
                booking.Status == BookingStatus.Waitlisted
                ? await GetWaitlistPositionAsync(
                    booking.EventId, booking.UserId)
                : null;

            result.Add(MapBooking(booking, position));
        }

        return result;
    }

    // Organiser and SuperAdmin event bookings
    public async Task<IEnumerable<BookingResponseDto>>
        GetEventBookingsAsync(
            int eventId,
            string userId,
            string role)
    {
        var eventEntity = await _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventId);

        if (eventEntity == null)
            throw new KeyNotFoundException("Event not found.");

        bool hasAccess =
            role == "SuperAdmin" ||
            (role == "Organiser" &&
             eventEntity.OrganiserId == userId);

        if (!hasAccess)
            throw new UnauthorizedAccessException(
                "You cannot manage bookings for this event.");

        var bookings = await _context.Bookings
            .AsNoTracking()
            .Include(b => b.Event)
            .Where(b => b.EventId == eventId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        var result = new List<BookingResponseDto>();

        foreach (var booking in bookings)
        {
            int? position =
                booking.Status == BookingStatus.Waitlisted
                ? await GetWaitlistPositionAsync(
                    booking.EventId, booking.UserId)
                : null;

            result.Add(MapBooking(booking, position));
        }

        return result;
    }

    // Cancel participant booking
    public async Task<bool> CancelBookingAsync(
        int bookingId,
        CancelBookingDto dto,
        string userId)
    {
        if (string.IsNullOrWhiteSpace(dto.CancellationReason) ||
            dto.CancellationReason.Length > 500)
        {
            throw new ArgumentException(
                "A valid cancellation reason is required.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var booking = await _context.Bookings
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            return false;

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException(
                "You can only cancel your own booking.");

        if (booking.Status == BookingStatus.Cancelled)
            throw new InvalidOperationException(
                "Booking is already cancelled.");

        if (booking.Event.Status != EventStatus.Published ||
            booking.Event.StartDateTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "Cancellation is closed for this event.");
        }

        bool wasConfirmed =
            booking.Status == BookingStatus.Confirmed;

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        booking.CancellationReason =
            dto.CancellationReason.Trim();

        var waitlist = await _context.Waitlists
            .FirstOrDefaultAsync(w =>
                w.EventId == booking.EventId &&
                w.UserId == userId &&
                w.Status == WaitlistStatus.Active);

        if (waitlist != null)
            waitlist.Status = WaitlistStatus.Cancelled;

        if (wasConfirmed)
            booking.Event.AvailableSeats++;

        await _context.SaveChangesAsync();

        // Collect promoted participants
        var promotionEmails =
            new List<(string UserId, string Message)>();

        await PromoteWaitlistAsync(
            booking.Event, promotionEmails);

        await transaction.CommitAsync();
        await transaction.DisposeAsync();

        // Send promotion emails after successful commit
        foreach (var email in promotionEmails)
        {
            await _notificationService.SendEmailNotificationAsync(
                email.UserId,
                "Waitlist Promotion",
                email.Message);
        }

        return true;
    }

    // Get participant waitlist history
    public async Task<IEnumerable<WaitlistResponseDto>>
        GetMyWaitlistAsync(string userId)
    {
        var waitlists = await _context.Waitlists
            .AsNoTracking()
            .Include(w => w.Event)
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.JoinedAt)
            .ToListAsync();

        var result = new List<WaitlistResponseDto>();

        foreach (var waitlist in waitlists)
        {
            var response = MapWaitlist(waitlist);

            if (waitlist.Status == WaitlistStatus.Active)
            {
                response.PriorityPosition =
                    await GetWaitlistPositionAsync(
                        waitlist.EventId, userId)
                    ?? waitlist.PriorityPosition;
            }

            result.Add(response);
        }

        return result;
    }

    // Cancel waitlist entry
    public async Task<bool> CancelWaitlistAsync(
        int waitlistId,
        string userId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var waitlist = await _context.Waitlists
            .Include(w => w.Event)
            .FirstOrDefaultAsync(w => w.Id == waitlistId);

        if (waitlist == null)
            return false;

        if (waitlist.UserId != userId)
            throw new UnauthorizedAccessException(
                "You can only cancel your own waitlist entry.");

        if (waitlist.Status != WaitlistStatus.Active)
            throw new InvalidOperationException(
                "Waitlist entry is no longer active.");

        waitlist.Status = WaitlistStatus.Cancelled;

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b =>
                b.EventId == waitlist.EventId &&
                b.UserId == userId &&
                b.Status == BookingStatus.Waitlisted);

        if (booking != null)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.UtcNow;
            booking.CancellationReason =
                "Participant left the waitlist.";
        }

        await _context.SaveChangesAsync();

        // Collect promoted participants
        var promotionEmails =
            new List<(string UserId, string Message)>();

        await PromoteWaitlistAsync(
            waitlist.Event, promotionEmails);

        await transaction.CommitAsync();
        await transaction.DisposeAsync();

        // Send promotion emails after successful commit
        foreach (var email in promotionEmails)
        {
            await _notificationService.SendEmailNotificationAsync(
                email.UserId,
                "Waitlist Promotion",
                email.Message);
        }

        return true;
    }

    // Automatically promote waitlisted participants
    private async Task PromoteWaitlistAsync(
        Event eventEntity,
        List<(string UserId, string Message)> promotionEmails)
    {
        if (eventEntity.Status != EventStatus.Published ||
            eventEntity.StartDateTime <= DateTime.UtcNow)
        {
            return;
        }

        while (eventEntity.AvailableSeats > 0)
        {
            var next = await _context.Waitlists
                .Include(w => w.User)
                .Where(w =>
                    w.EventId == eventEntity.Id &&
                    w.Status == WaitlistStatus.Active)
                .OrderBy(w => w.PriorityPosition)
                .ThenBy(w => w.Id)
                .FirstOrDefaultAsync();

            if (next == null)
                break;

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.EventId == eventEntity.Id &&
                    b.UserId == next.UserId &&
                    b.Status == BookingStatus.Waitlisted);

            if (!next.User.IsActive || booking == null)
            {
                next.Status = WaitlistStatus.Cancelled;

                if (booking != null)
                {
                    booking.Status = BookingStatus.Cancelled;
                    booking.CancelledAt = DateTime.UtcNow;
                    booking.CancellationReason =
                        "Participant account is inactive.";
                }

                await _context.SaveChangesAsync();
                continue;
            }

            bool alreadyConfirmed = await _context.Bookings
                .AnyAsync(b =>
                    b.EventId == eventEntity.Id &&
                    b.UserId == next.UserId &&
                    b.Status == BookingStatus.Confirmed);

            if (alreadyConfirmed)
            {
                next.Status = WaitlistStatus.Cancelled;
                booking.Status = BookingStatus.Cancelled;
                booking.CancelledAt = DateTime.UtcNow;
                booking.CancellationReason =
                    "Participant already has a confirmed booking.";

                await _context.SaveChangesAsync();
                continue;
            }

            // Confirm booking and promote waitlist entry
            booking.Status = BookingStatus.Confirmed;
            next.Status = WaitlistStatus.Promoted;

            eventEntity.AvailableSeats--;

            await _context.SaveChangesAsync();

            // Create in-app notification
            await _notificationService.CreateNotificationAsync(
                next.UserId,
                "Waitlist Promotion",
                $"Good news! A seat is now available for '{eventEntity.Title}'. " +
                $"Your booking is confirmed. Ticket code: {booking.TicketCode}.",
                NotificationType.WaitlistPromoted);

            // Collect email details for sending after commit
            promotionEmails.Add((
                next.UserId,
                $"Good news! A seat is now available for '{eventEntity.Title}'. " +
                $"Your booking is confirmed. Ticket code: {booking.TicketCode}."));
        }
    }
}
