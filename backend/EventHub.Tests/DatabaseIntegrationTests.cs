
using EventHub.API.Data;
using EventHub.API.Models;
using EventHub.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EventHub.Tests;

[Trait("Category", "Integration")]
public class DatabaseIntegrationTests : IAsyncLifetime
{
    private readonly EventHubDbContext _context;

    public DatabaseIntegrationTests()
    {
        var databaseName =
            $"EventHub_Test_{Guid.NewGuid():N}";

        var connectionString =
            $@"Server=(localdb)\MSSQLLocalDB;" +
            $"Database={databaseName};" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        var options =
            new DbContextOptionsBuilder<EventHubDbContext>()
                .UseSqlServer(connectionString)
                .Options;

        _context = new EventHubDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await _context.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        try
        {
            await _context.Database.EnsureDeletedAsync();
        }
        finally
        {
            await _context.DisposeAsync();
        }
    }

    private async Task<ApplicationUser> CreateUserAsync()
    {
        var id = Guid.NewGuid().ToString("N");

        var user = new ApplicationUser
        {
            Id = id,
            FullName = "Test User",
            UserName = $"{id}@example.com",
            NormalizedUserName =
                $"{id}@example.com".ToUpperInvariant(),
            Email = $"{id}@example.com",
            NormalizedEmail =
                $"{id}@example.com".ToUpperInvariant(),
            IsActive = true,
            SecurityStamp = Guid.NewGuid().ToString()
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;
    }

    private async Task<Category> CreateCategoryAsync()
    {
        var category = new Category
        {
            Name = $"Workshop-{Guid.NewGuid():N}",
            Description = "Integration test category",
            IsActive = true
        };

        _context.Categories.Add(category);

        await _context.SaveChangesAsync();

        return category;
    }

    private async Task<Event> CreateEventAsync(
        int capacity = 10)
    {
        var organiser = await CreateUserAsync();
        var category = await CreateCategoryAsync();

        var eventEntity = new Event
        {
            Title = "Integration Test Event",
            Description = "Temporary test event",
            CategoryId = category.Id,
            OrganiserId = organiser.Id,
            Location = "Bhopal",
            Venue = "Test Hall",
            MaxCapacity = capacity,
            AvailableSeats = capacity,
            Status = EventStatus.Published,
            StartDateTime = DateTime.UtcNow.AddDays(2),
            EndDateTime = DateTime.UtcNow.AddDays(2)
                .AddHours(2)
        };

        _context.Events.Add(eventEntity);

        await _context.SaveChangesAsync();

        return eventEntity;
    }

    private async Task<Booking> CreateBookingAsync(
        Event eventEntity,
        ApplicationUser user,
        BookingStatus status = BookingStatus.Confirmed)
    {
        var booking = new Booking
        {
            EventId = eventEntity.Id,
            UserId = user.Id,
            TicketCode = $"EH-{Guid.NewGuid():N}",
            Status = status,
            BookingDate = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);

        await _context.SaveChangesAsync();

        return booking;
    }

    // Test 1: Database connection and migrations

    [Fact]
    public async Task Database_ConnectsAndAppliesMigrations()
    {
        Assert.True(
            await _context.Database.CanConnectAsync());

        var pendingMigrations =
            await _context.Database.GetPendingMigrationsAsync();

        Assert.Empty(pendingMigrations);

        var appliedMigrations =
            await _context.Database.GetAppliedMigrationsAsync();

        Assert.Contains(
            appliedMigrations,
            m => m.EndsWith("_AddBookingAttendance"));

        Assert.Contains(
            appliedMigrations,
            m => m.EndsWith("_AddBookingReminderSentAt"));
    }

    // Test 2: User storage

    [Fact]
    public async Task User_CanBeSavedAndRetrieved()
    {
        var user = await CreateUserAsync();

        _context.ChangeTracker.Clear();

        var savedUser = await _context.Users
            .SingleAsync(u => u.Id == user.Id);

        Assert.Equal("Test User", savedUser.FullName);
        Assert.Equal(user.Email, savedUser.Email);
        Assert.True(savedUser.IsActive);
    }

    // Test 3: Category storage

    [Fact]
    public async Task Category_CanBeSavedAndRetrieved()
    {
        var category = await CreateCategoryAsync();

        _context.ChangeTracker.Clear();

        var savedCategory = await _context.Categories
            .SingleAsync(c => c.Id == category.Id);

        Assert.Equal(category.Name, savedCategory.Name);
        Assert.True(savedCategory.IsActive);
    }

    // Test 4: Event relationships

    [Fact]
    public async Task Event_RelationshipsAreStoredCorrectly()
    {
        var eventEntity = await CreateEventAsync();

        _context.ChangeTracker.Clear();

        var savedEvent = await _context.Events
            .Include(e => e.Category)
            .Include(e => e.Organiser)
            .SingleAsync(e => e.Id == eventEntity.Id);

        Assert.Equal(
            "Integration Test Event",
            savedEvent.Title);

        Assert.NotNull(savedEvent.Category);
        Assert.NotNull(savedEvent.Organiser);
        Assert.Equal(10, savedEvent.MaxCapacity);
        Assert.Equal(10, savedEvent.AvailableSeats);
        Assert.Equal(
            EventStatus.Published,
            savedEvent.Status);
    }

    // Test 5: Booking storage

    [Fact]
    public async Task Booking_CanBeSavedAndRetrieved()
    {
        var eventEntity = await CreateEventAsync();
        var participant = await CreateUserAsync();

        var booking = await CreateBookingAsync(
            eventEntity,
            participant);

        _context.ChangeTracker.Clear();

        var savedBooking = await _context.Bookings
            .Include(b => b.Event)
            .Include(b => b.User)
            .SingleAsync(b => b.Id == booking.Id);

        Assert.Equal(
            BookingStatus.Confirmed,
            savedBooking.Status);

        Assert.Equal(
            eventEntity.Id,
            savedBooking.EventId);

        Assert.Equal(
            participant.Id,
            savedBooking.UserId);

        Assert.StartsWith(
            "EH-",
            savedBooking.TicketCode);
    }

    // Test 6: Duplicate confirmed booking prevention

    [Fact]
    public async Task DuplicateConfirmedBooking_IsRejected()
    {
        var eventEntity = await CreateEventAsync();
        var participant = await CreateUserAsync();

        await CreateBookingAsync(
            eventEntity,
            participant);

        var duplicate = new Booking
        {
            EventId = eventEntity.Id,
            UserId = participant.Id,
            TicketCode = $"EH-{Guid.NewGuid():N}",
            Status = BookingStatus.Confirmed
        };

        _context.Bookings.Add(duplicate);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => _context.SaveChangesAsync());
    }

    // Test 7: Waitlist storage

    [Fact]
    public async Task Waitlist_CanBeSavedAndRetrieved()
    {
        var eventEntity = await CreateEventAsync(1);
        var confirmedUser = await CreateUserAsync();
        var waitingUser = await CreateUserAsync();

        await CreateBookingAsync(
            eventEntity,
            confirmedUser);

        eventEntity.AvailableSeats = 0;

        await CreateBookingAsync(
            eventEntity,
            waitingUser,
            BookingStatus.Waitlisted);

        var waitlist = new Waitlist
        {
            EventId = eventEntity.Id,
            UserId = waitingUser.Id,
            PriorityPosition = 1,
            Status = WaitlistStatus.Active
        };

        _context.Waitlists.Add(waitlist);

        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var savedWaitlist = await _context.Waitlists
            .SingleAsync(w => w.Id == waitlist.Id);

        Assert.Equal(1, savedWaitlist.PriorityPosition);
        Assert.Equal(
            WaitlistStatus.Active,
            savedWaitlist.Status);

        Assert.Equal(
            waitingUser.Id,
            savedWaitlist.UserId);
    }

    // Test 8: Notification storage

    [Fact]
    public async Task Notification_CanBeSavedAndMarkedAsRead()
    {
        var user = await CreateUserAsync();

        var notification = new Notification
        {
            UserId = user.Id,
            Title = "Booking Confirmed",
            Message = "Your test booking is confirmed.",
            Type = NotificationType.BookingConfirmation
        };

        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var savedNotification =
            await _context.Notifications
                .SingleAsync(n => n.Id == notification.Id);

        Assert.False(savedNotification.IsRead);

        savedNotification.IsRead = true;

        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var updatedNotification =
            await _context.Notifications
                .SingleAsync(n => n.Id == notification.Id);

        Assert.True(updatedNotification.IsRead);
    }

    // Test 9: Attendance and reminder timestamps

    [Fact]
    public async Task Booking_AttendanceAndReminderArePersisted()
    {
        var eventEntity = await CreateEventAsync();
        var participant = await CreateUserAsync();

        var booking = await CreateBookingAsync(
            eventEntity,
            participant);

        var timestamp = DateTime.UtcNow;

        booking.AttendedAt = timestamp;
        booking.ReminderSentAt = timestamp.AddHours(-1);

        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var savedBooking = await _context.Bookings
            .SingleAsync(b => b.Id == booking.Id);

        Assert.NotNull(savedBooking.AttendedAt);
        Assert.NotNull(savedBooking.ReminderSentAt);

        Assert.Equal(
            timestamp,
            savedBooking.AttendedAt.Value);

        Assert.Equal(
            timestamp.AddHours(-1),
            savedBooking.ReminderSentAt.Value);
    }

    // Test 10: Actual ReportService database query

    [Fact]
    public async Task ReportService_ReturnsCorrectDatabaseReport()
    {
        var eventEntity = await CreateEventAsync(10);

        var participant1 = await CreateUserAsync();
        var participant2 = await CreateUserAsync();

        var booking1 = await CreateBookingAsync(
            eventEntity,
            participant1);

        await CreateBookingAsync(
            eventEntity,
            participant2);

        booking1.AttendedAt = DateTime.UtcNow;

        eventEntity.AvailableSeats = 8;

        await _context.SaveChangesAsync();

        _context.ChangeTracker.Clear();

        var reportService = new ReportService(_context);

        var report = await reportService.GetEventReportAsync(
            eventEntity.Id,
            eventEntity.OrganiserId,
            "Organiser");

        Assert.NotNull(report);
        Assert.Equal(2, report.TotalBookings);
        Assert.Equal(2, report.ConfirmedBookings);
        Assert.Equal(1, report.TotalAttendance);
        Assert.Equal(8, report.AvailableSeats);
        Assert.Equal(20m, report.OccupancyPercentage);
        Assert.Equal(50m, report.AttendancePercentage);

        var unauthorizedReport =
            await reportService.GetEventReportAsync(
                eventEntity.Id,
                "another-organiser",
                "Organiser");

        Assert.Null(unauthorizedReport);
    }
}
