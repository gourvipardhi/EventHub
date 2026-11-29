
using EventHub.API.Models;
using Microsoft.AspNetCore.Identity;

namespace EventHub.API.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var context = scope.ServiceProvider
            .GetRequiredService<EventHubDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        // 1. Seed Identity Roles
        string[] roleNames =
        {
            "SuperAdmin",
            "Organiser",
            "Participant"
        };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create role: {roleName}");
                }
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

        // 3. Seed Initial SuperAdmin
        var adminEmail = configuration["SuperAdmin:Email"];
        var adminPassword = configuration["SuperAdmin:Password"];

        var existingAdmins = await userManager
            .GetUsersInRoleAsync("SuperAdmin");

        if (existingAdmins.Count > 0)
            return;

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var existingUser = await userManager
            .FindByEmailAsync(adminEmail);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "SuperAdmin email is already registered. Use a dedicated admin email.");
        }

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "EventHub SuperAdmin",
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var createResult = await userManager
            .CreateAsync(admin, adminPassword);

        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ",
                createResult.Errors.Select(e => e.Description));

            throw new InvalidOperationException(
                $"SuperAdmin creation failed: {errors}");
        }

        var roleResult = await userManager
            .AddToRoleAsync(admin, "SuperAdmin");

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(admin);

            throw new InvalidOperationException(
                "Failed to assign SuperAdmin role.");
        }
    }
}
