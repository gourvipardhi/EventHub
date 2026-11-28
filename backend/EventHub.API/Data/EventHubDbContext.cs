using EventHub.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Data;

/// <summary>
/// Entity Framework Core database context for EventHub, integrating ASP.NET Core Identity.
/// </summary>
public class EventHubDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public EventHubDbContext(DbContextOptions<EventHubDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Waitlist> Waitlists => Set<Waitlist>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // 1. Category Configuration
        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Name)
                  .IsUnique();
        });

        // 2. Event Configuration
        builder.Entity<Event>(entity =>
        {
            // Relationship: Event -> Organiser (ApplicationUser)
            entity.HasOne(e => e.Organiser)
                  .WithMany(u => u.OrganizedEvents)
                  .HasForeignKey(e => e.OrganiserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relationship: Event -> Category
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Events)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Search and filtering performance indexes
            entity.HasIndex(e => new { e.Status, e.StartDateTime });
            entity.HasIndex(e => e.CategoryId);
        });

        // 3. Booking Configuration
        builder.Entity<Booking>(entity =>
        {
            // Unique human-readable ticket code (e.g. EH-2026-XXXX)
            entity.HasIndex(b => b.TicketCode)
                  .IsUnique();

            // Relationship: Booking -> Event
            entity.HasOne(b => b.Event)
                  .WithMany(e => e.Bookings)
                  .HasForeignKey(b => b.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Booking -> User (Participant)
            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Filtered Unique Index: Prevents duplicate active/confirmed bookings by the same user for the same event
            entity.HasIndex(b => new { b.EventId, b.UserId })
                  .HasFilter("[Status] = 1") // 1 = Confirmed
                  .IsUnique();
        });

        // 4. Waitlist Configuration
        builder.Entity<Waitlist>(entity =>
        {
            // Relationship: Waitlist -> Event
            entity.HasOne(w => w.Event)
                  .WithMany(e => e.WaitlistEntries)
                  .HasForeignKey(w => w.EventId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Waitlist -> User
            entity.HasOne(w => w.User)
                  .WithMany(u => u.WaitlistEntries)
                  .HasForeignKey(w => w.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Filtered Unique Index: Prevents duplicate active waitlist requests by the same user for the same event
            entity.HasIndex(w => new { w.EventId, w.UserId })
                  .HasFilter("[Status] = 1") // 1 = Active
                  .IsUnique();

            // Priority queue order index
            entity.HasIndex(w => new { w.EventId, w.PriorityPosition });
        });

        // 5. Notification Configuration
        builder.Entity<Notification>(entity =>
        {
            // Relationship: Notification -> User
            entity.HasOne(n => n.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Index for rapid unread count & user inbox queries
            entity.HasIndex(n => new { n.UserId, n.IsRead });
        });
    }
}
