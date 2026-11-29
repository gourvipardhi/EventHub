using System.ComponentModel.DataAnnotations;

namespace EventHub.API.DTOs.Users;

/// <summary>
/// DTO for assigning a role to a user. Only SuperAdmin can call this endpoint.
/// </summary>
public class AssignRoleDto
{
    [Required(ErrorMessage = "User ID is required.")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required.")]
    public string Role { get; set; } = string.Empty;
}
