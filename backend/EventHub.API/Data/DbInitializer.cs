using EventHub.API.Models;
using Microsoft.AspNetCore.Identity;

namespace EventHub.API.Data;

/// <summary>
/// Seeds initial database roles and standard event categories.
/// Does NOT hardcode user passwords.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = scope.ServiceProvider.GetRequiredService<EventHubDbContext>();

        // 1. Seed Identity Roles
        string[] roleNames = ["SuperAdmin", "Organiser", "Participant"];
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // 2. Seed Default Categories
        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category
                {
                    Name = "Technology",
                    Description = "Software development, cloud computing, and emerging tech conferences."
                },
                new Category
                {
                    Name = "Workshop",
                    Description = "Hands-on practical training and interactive learning sessions."
                },
                new Category
                {
                    Name = "Seminar",
                    Description = "Keynote presentations, panel discussions, and guest lectures."
                },
                new Category
                {
                    Name = "Corporate",
                    Description = "Company annual meetings, product launches, and business networking."
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
