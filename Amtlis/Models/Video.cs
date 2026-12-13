using System.ComponentModel.DataAnnotations;
using Amtlis.Models.Enums;

namespace Amtlis.Models;

public class Video
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ChannelId { get; set; }
    public Channel Channel { get; set; } = null!;

    public VideoType Type { get; set; } = VideoType.Standard;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(500)]
    public string VideoUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ThumbnailUrl { get; set; }

    public int DurationSeconds { get; set; }
    public int ViewsCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
