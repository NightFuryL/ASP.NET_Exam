namespace Amtlis.DTOs;

public class ChannelProfileDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string? BannerUrl { get; set; }
    public string? AccentColorHex { get; set; }
    public int SubscribersCount { get; set; }
    public int VideosCount { get; set; }
    public bool IsSubscribed { get; set; }
    public bool IsOwner { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ChannelSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public int SubscribersCount { get; set; }
}

public class UpdateChannelDto
{
    public string Name { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AccentColorHex { get; set; }
    public IFormFile? Avatar { get; set; }
    public IFormFile? Banner { get; set; }
}

public record SubscriptionToggleResponse(
    Guid ChannelId,
    bool IsSubscribed,
    int SubscribersCount
);
