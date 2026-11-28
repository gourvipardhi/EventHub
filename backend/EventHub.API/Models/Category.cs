using System.ComponentModel.DataAnnotations;

namespace EventHub.API.Models;

/// <summary>
/// Event classification category (e.g. Conference, Workshop, Seminar).
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
