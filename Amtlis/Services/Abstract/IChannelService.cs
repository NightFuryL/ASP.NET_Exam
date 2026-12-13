using Amtlis.DTOs;
using Amtlis.DTOs.Common;
using Amtlis.Models.Enums;

namespace Amtlis.Services.Abstract;

public interface IChannelService
{
    Task<ChannelProfileDto?> GetProfileAsync(string handleOrId, Guid? currentUserId, CancellationToken cancellationToken);
    Task<PageResponse<VideoCardDto>?> GetChannelVideosAsync(string handleOrId, VideoType? type, int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<ChannelProfileDto> UpdateMyChannelAsync(Guid userId, UpdateChannelDto dto, CancellationToken cancellationToken);
    Task<SubscriptionToggleResponse> ToggleSubscriptionAsync(Guid userId, Guid channelId, CancellationToken cancellationToken);
    Task<List<ChannelSummaryDto>> GetSubscriptionsAsync(Guid userId, CancellationToken cancellationToken);
}
