
using System.Security.Claims;
using System.Data;
using EventHub.API.Data;
using EventHub.API.DTOs.Users;
using EventHub.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UsersController> _logger;
    private readonly EventHubDbContext _context;

    private static readonly HashSet<string> ValidRoles =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "SuperAdmin",
            "Organiser",
            "Participant"
        };

    public UsersController(
        UserManager<ApplicationUser> userManager,
        ILogger<UsersController> logger,
        EventHubDbContext context)
    {
        _userManager = userManager;
        _logger = logger;
        _context = context;
    }

    // GET: api/users
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userManager.Users
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var result = new List<UserListItemDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            result.Add(new UserListItemDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email!,
                Role = roles.Count == 1
                    ? roles[0]
                    : "Invalid role",
                CreatedAt = DateTime.SpecifyKind(user.CreatedAt, DateTimeKind.Utc),
                IsActive = user.IsActive
            });
        }

        return Ok(result);
    }

    // PATCH: api/users/{id}/role
    [HttpPatch("{id}/role")]
    public async Task<IActionResult> AssignRole(
        string id,
        [FromBody] AssignRoleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var newRole = ValidRoles.FirstOrDefault(role =>
            string.Equals(
                role,
                dto.Role,
                StringComparison.OrdinalIgnoreCase));

        if (newRole == null)
        {
            return BadRequest(new
            {
                message = "Invalid role."
            });
        }

        var currentUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (id == currentUserId && newRole != "SuperAdmin")
        {
            return BadRequest(new
            {
                message = "You cannot remove your own SuperAdmin role."
            });
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        var currentRoles =
            await _userManager.GetRolesAsync(user);

        if (currentRoles.Count == 1 &&
            currentRoles.Contains(newRole))
        {
            return NoContent();
        }

        if (user.IsActive &&
            currentRoles.Contains("SuperAdmin") &&
            newRole != "SuperAdmin")
        {
            var admins = await _userManager
                .GetUsersInRoleAsync("SuperAdmin");

            if (!admins.Any(a => a.IsActive && a.Id != id))
            {
                return BadRequest(new
                {
                    message = "At least one active SuperAdmin is required."
                });
            }
        }

        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager
                .RemoveFromRolesAsync(user, currentRoles);

            if (!removeResult.Succeeded)
            {
                await transaction.RollbackAsync();

                return BadRequest(new
                {
                    message = "Failed to remove existing roles."
                });
            }
        }

        var addResult = await _userManager
            .AddToRoleAsync(user, newRole);

        if (!addResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Failed to assign the new role."
            });
        }

        var stampResult = await _userManager
            .UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Failed to update account security."
            });
        }

        await transaction.CommitAsync();

        _logger.LogInformation(
            "Admin {AdminId} assigned role {Role} to user {UserId}.",
            currentUserId,
            newRole,
            user.Id);

        return NoContent();
    }

    // PATCH: api/users/{id}/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ToggleStatus(string id)
    {
        var currentUserId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (id == currentUserId)
        {
            return BadRequest(new
            {
                message = "You cannot deactivate your own account."
            });
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        if (user.IsActive &&
            await _userManager.IsInRoleAsync(user, "SuperAdmin"))
        {
            var admins = await _userManager
                .GetUsersInRoleAsync("SuperAdmin");

            if (!admins.Any(a => a.IsActive && a.Id != id))
            {
                return BadRequest(new
                {
                    message = "The last active SuperAdmin cannot be deactivated."
                });
            }
        }

        user.IsActive = !user.IsActive;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Failed to update user status."
            });
        }

        var stampResult = await _userManager
            .UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return BadRequest(new
            {
                message = "Failed to update account security."
            });
        }

        await transaction.CommitAsync();

        _logger.LogInformation(
            "Admin {AdminId} updated user {UserId}. Active: {IsActive}.",
            currentUserId,
            user.Id,
            user.IsActive);

        return Ok(new
        {
            userId = user.Id,
            isActive = user.IsActive
        });
    }
}
