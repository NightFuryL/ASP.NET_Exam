using System.ComponentModel.DataAnnotations;

namespace Amtlis.Models;

public class Channel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Handle { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Bio { get; set; }

    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    [MaxLength(500)]
    public string? BannerUrl { get; set; }

    [MaxLength(7)]
    public string? AccentColorHex { get; set; }

    public int SubscribersCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Video> Videos { get; set; } = new();
    public List<Subscription> Subscriptions { get; set; } = new();
}
