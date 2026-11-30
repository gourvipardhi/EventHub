
using System.Data;
using EventHub.API.Data;
using EventHub.API.DTOs.Events;
using EventHub.API.Models;
using EventHub.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Services.Implementations;

public class EventService : IEventService
{

    private readonly EventHubDbContext _context;
    private readonly INotificationService _notificationService;

    public EventService(
        EventHubDbContext context,
        INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }


    private IQueryable<Event> EventQuery()
    {
        return _context.Events
            .Include(e => e.Category)
            .Include(e => e.Organiser);
    }

    private static EventResponseDto MapToDto(Event e)
    {
        return new EventResponseDto
        {
            Id = e.Id,
            Title = e.Title,
            Description = e.Description,
            CategoryId = e.CategoryId,
            CategoryName = e.Category.Name,
            StartDateTime = DateTime.SpecifyKind(e.StartDateTime, DateTimeKind.Utc),
            EndDateTime = DateTime.SpecifyKind(e.EndDateTime, DateTimeKind.Utc),
            Location = e.Location,
            Venue = e.Venue,
            MaxCapacity = e.MaxCapacity,
            AvailableSeats = e.AvailableSeats,
            Status = e.Status.ToString(),
            OrganiserId = e.OrganiserId,
            OrganiserName = e.Organiser.FullName,
            CreatedAt = DateTime.SpecifyKind(e.CreatedAt, DateTimeKind.Utc),
            CancelledAt = e.CancelledAt.HasValue ? DateTime.SpecifyKind(e.CancelledAt.Value, DateTimeKind.Utc) : null,
            CancellationReason = e.CancellationReason
        };
    }

    private static bool CanManage(
        Event e, string userId, string role)
    {
        return role == "SuperAdmin" ||
            (role == "Organiser" &&
             e.OrganiserId == userId);
    }

    private static void ValidateDates(
        DateTime start, DateTime end)
    {
        if (start.Kind != DateTimeKind.Utc ||
            end.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException(
                "Event dates must be provided in UTC.");
        }

        if (start <= DateTime.UtcNow)
        {
            throw new ArgumentException(
                "Event start date must be in the future.");
        }

        if (end <= start)
        {
            throw new ArgumentException(
                "End date must be after start date.");
        }
    }

    private async Task ValidateCategoryAsync(int categoryId)
    {
        bool exists = await _context.Categories
            .AnyAsync(c => c.Id == categoryId && c.IsActive);

        if (!exists)
        {
            throw new ArgumentException(
                "Invalid or inactive category.");
        }
    }

    // Create a new draft event
    public async Task<EventResponseDto> CreateEventAsync(
        CreateEventDto dto, string organiserId)
    {
        ValidateDates(dto.StartDateTime, dto.EndDateTime);

        await ValidateCategoryAsync(dto.CategoryId);

        if (dto.MaxCapacity < 1)
            throw new ArgumentException("Invalid capacity.");

        var e = new Event
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CategoryId = dto.CategoryId,
            StartDateTime = dto.StartDateTime,
            EndDateTime = dto.EndDateTime,
            Location = dto.Location.Trim(),
            Venue = dto.Venue.Trim(),
            MaxCapacity = dto.MaxCapacity,
            AvailableSeats = dto.MaxCapacity,
            OrganiserId = organiserId,
            Status = EventStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        _context.Events.Add(e);
        await _context.SaveChangesAsync();

        var createdEvent = await EventQuery()
            .FirstAsync(x => x.Id == e.Id);

        return MapToDto(createdEvent);
    }

    // Get event details
    public async Task<EventResponseDto?> GetEventByIdAsync(
        int eventId, string userId, string role)
    {
        var e = await EventQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == eventId);

        if (e == null)
            return null;

        if (e.Status != EventStatus.Published &&
            !CanManage(e, userId, role))
        {
            return null;
        }

        return MapToDto(e);
    }

    // Browse published events with filters
    public async Task<IEnumerable<EventResponseDto>>
        GetPublishedEventsAsync(
            string? search,
            int? categoryId,
            string? location,
            int page = 1,
            int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        if ((long)(page - 1) * pageSize > int.MaxValue)
            throw new ArgumentException("Invalid page number.");

        var now = DateTime.UtcNow;

        var query = EventQuery()
            .AsNoTracking()
            .Where(e =>
                e.Status == EventStatus.Published &&
                e.StartDateTime > now);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            query = query.Where(e =>
                e.Title.Contains(search) ||
                e.Description.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(e =>
                e.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            location = location.Trim();

            query = query.Where(e =>
                e.Location.Contains(location));
        }

        var events = await query
            .OrderBy(e => e.StartDateTime)
            .ThenBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return events.Select(MapToDto).ToList();
    }

    // Get events belonging to an organiser
    public async Task<IEnumerable<EventResponseDto>>
        GetOrganiserEventsAsync(string organiserId)
    {
        var events = await EventQuery()
            .AsNoTracking()
            .Where(e => e.OrganiserId == organiserId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        return events.Select(MapToDto).ToList();
    }

    // Get all events for SuperAdmin
    public async Task<IEnumerable<EventResponseDto>>
        GetAllEventsAsync()
    {
        var events = await EventQuery()
            .AsNoTracking()
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        return events.Select(MapToDto).ToList();
    }

    // Update an existing event
    public async Task<EventResponseDto?> UpdateEventAsync(
        int eventId,
        UpdateEventDto dto,
        string userId,
        string role)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var e = await EventQuery()
            .FirstOrDefaultAsync(x => x.Id == eventId);

        if (e == null)
            return null;

        if (!CanManage(e, userId, role))
            throw new UnauthorizedAccessException();

        if (e.Status == EventStatus.Cancelled ||
            e.Status == EventStatus.Completed ||
            e.StartDateTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "Cancelled, completed or started events cannot be updated.");
        }

        ValidateDates(dto.StartDateTime, dto.EndDateTime);

        await ValidateCategoryAsync(dto.CategoryId);

        int confirmedBookings = await _context.Bookings
            .CountAsync(b =>
                b.EventId == eventId &&
                b.Status == BookingStatus.Confirmed);

        if (dto.MaxCapacity < 1 ||
            dto.MaxCapacity < confirmedBookings)
        {
            throw new ArgumentException(
                "Capacity cannot be less than confirmed bookings or one.");
        }

        bool hasWaitlist = await _context.Waitlists
            .AnyAsync(w =>
                w.EventId == eventId &&
                w.Status == WaitlistStatus.Active);

        if (hasWaitlist && dto.MaxCapacity > e.MaxCapacity)
        {
            throw new InvalidOperationException(
                "Capacity cannot be increased while an active waitlist exists.");
        }

        e.Title = dto.Title.Trim();
        e.Description = dto.Description.Trim();
        e.CategoryId = dto.CategoryId;
        e.StartDateTime = dto.StartDateTime;
        e.EndDateTime = dto.EndDateTime;
        e.Location = dto.Location.Trim();
        e.Venue = dto.Venue.Trim();
        e.MaxCapacity = dto.MaxCapacity;
        e.AvailableSeats =
            dto.MaxCapacity - confirmedBookings;

        await _context.SaveChangesAsync();

        await _context.Entry(e)
            .Reference(x => x.Category)
            .LoadAsync();

        await transaction.CommitAsync();

        return MapToDto(e);
    }

    // Publish a draft event
    public async Task<bool> PublishEventAsync(
        int eventId,
        string userId,
        string role)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var e = await _context.Events
            .FindAsync(eventId);

        if (e == null)
            return false;

        if (!CanManage(e, userId, role))
            throw new UnauthorizedAccessException();

        if (e.Status != EventStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft events can be published.");
        }

        if (e.StartDateTime <= DateTime.UtcNow ||
            e.EndDateTime <= e.StartDateTime)
        {
            throw new InvalidOperationException(
                "Event dates are invalid or have passed.");
        }

        await ValidateCategoryAsync(e.CategoryId);

        e.Status = EventStatus.Published;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    // Cancel event without deleting booking history
    public async Task<bool> CancelEventAsync(
        int eventId,
        CancelEventDto dto,
        string userId,
        string role)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var e = await _context.Events
            .FindAsync(eventId);

        if (e == null)
            return false;

        if (!CanManage(e, userId, role))
            throw new UnauthorizedAccessException();

        if (e.Status == EventStatus.Cancelled ||
            e.Status == EventStatus.Completed ||
            e.EndDateTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "This event cannot be cancelled.");
        }

        if (string.IsNullOrWhiteSpace(dto.CancellationReason))
        {
            throw new ArgumentException(
                "Cancellation reason is required.");
        }

        var now = DateTime.UtcNow;
        var reason = dto.CancellationReason.Trim();

        e.Status = EventStatus.Cancelled;
        e.CancelledAt = now;
        e.CancellationReason = reason;

        var bookings = await _context.Bookings
            .Where(b =>
                b.EventId == eventId &&
                (b.Status == BookingStatus.Confirmed ||
                 b.Status == BookingStatus.Waitlisted))
            .ToListAsync();

        foreach (var booking in bookings)
        {
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = now;
            booking.CancellationReason = reason;
        }

        var waitlists = await _context.Waitlists
            .Where(w =>
                w.EventId == eventId &&
                w.Status == WaitlistStatus.Active)
            .ToListAsync();

        foreach (var entry in waitlists)
        {
            entry.Status = WaitlistStatus.Cancelled;
        }


        e.AvailableSeats = 0;

        var affectedUserIds = bookings
            .Select(b => b.UserId)
            .Concat(waitlists.Select(w => w.UserId))
            .Distinct()
            .ToList();

        await _context.SaveChangesAsync();

        foreach (var affectedUserId in affectedUserIds)
        {
            await _notificationService.CreateNotificationAsync(
                affectedUserId,
                "Event Cancelled",
                $"The event '{e.Title}' has been cancelled. " +
                $"Reason: {reason}",
                NotificationType.EventCancelled);
        }


        await transaction.CommitAsync();
        await transaction.DisposeAsync();

        // Send cancellation emails after successful commit
        foreach (var affectedUserId in affectedUserIds)
        {
            await _notificationService.SendEmailNotificationAsync(
                affectedUserId,
                "Event Cancelled",
                $"The event '{e.Title}' has been cancelled. " +
                $"Reason: {reason}");
        }

        return true;


    }
}
