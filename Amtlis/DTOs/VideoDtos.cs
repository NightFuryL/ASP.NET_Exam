using Amtlis.Models.Enums;

namespace Amtlis.DTOs;

public class VideoQueryParams
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value <= 0 ? 10 : value);
    }

    public string? Search { get; set; }
    public VideoType? Type { get; set; }
    public Guid? ChannelId { get; set; }

    public string? SortBy { get; set; } = "CreatedAt";
    public bool IsSortDescending { get; set; } = true;
}

public class VideoCardDto
{
    public Guid Id { get; set; }
    public VideoType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int DurationSeconds { get; set; }
    public int ViewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid ChannelId { get; set; }
    public string ChannelName { get; set; } = string.Empty;
    public string ChannelHandle { get; set; } = string.Empty;
    public string? ChannelAvatarUrl { get; set; }
}

public class VideoDetailsDto
{
    public Guid Id { get; set; }
    public VideoType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string VideoUrl { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int DurationSeconds { get; set; }
    public int ViewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid ChannelId { get; set; }
    public string ChannelName { get; set; } = string.Empty;
    public string ChannelHandle { get; set; } = string.Empty;
    public string? ChannelAvatarUrl { get; set; }
    public int ChannelSubscribersCount { get; set; }
    public bool IsSubscribed { get; set; }
}

public class CreateVideoDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string VideoUrl { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public VideoType Type { get; set; } = VideoType.Standard;
    public IFormFile? Thumbnail { get; set; }
}

public class UpdateVideoDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string VideoUrl { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public VideoType Type { get; set; } = VideoType.Standard;
    public IFormFile? Thumbnail { get; set; }
}

public record VideoViewResponse(
    Guid VideoId,
    int ViewsCount
);
