using System.ComponentModel.DataAnnotations;
using Amtlis.Common.Constants;

namespace Amtlis.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Role { get; set; } = AppRoles.User;

    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Channel? Channel { get; set; }
    public List<Subscription> Subscriptions { get; set; } = new();
}
