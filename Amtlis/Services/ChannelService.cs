using Amtlis.Data;
using Amtlis.DTOs;
using Amtlis.DTOs.Common;
using Amtlis.Models;
using Amtlis.Models.Enums;
using Amtlis.Services.Abstract;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Amtlis.Services;

public class ChannelService : IChannelService
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;

    public ChannelService(AppDbContext dbContext, IMapper mapper, IFileService fileService)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _fileService = fileService;
    }

    public async Task<ChannelProfileDto?> GetProfileAsync(
        string handleOrId,
        Guid? currentUserId,
        CancellationToken cancellationToken)
    {
        var channel = await BuildChannelLookupQuery(handleOrId)
            .Include(c => c.Videos)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (channel == null)
        {
            return null;
        }

        var dto = _mapper.Map<ChannelProfileDto>(channel);
        dto.IsOwner = currentUserId.HasValue && channel.UserId == currentUserId.Value;

        if (currentUserId.HasValue && !dto.IsOwner)
        {
            dto.IsSubscribed = await _dbContext.Subscriptions
                .AnyAsync(s => s.SubscriberUserId == currentUserId.Value && s.ChannelId == channel.Id, cancellationToken);
        }

        return dto;
    }

    public async Task<PageResponse<VideoCardDto>?> GetChannelVideosAsync(
        string handleOrId,
        VideoType? type,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var channelId = await BuildChannelLookupQuery(handleOrId)
            .AsNoTracking()
            .Select(c => (Guid?)c.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (!channelId.HasValue)
        {
            return null;
        }

        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize > 50 ? 50 : (pageSize <= 0 ? 10 : pageSize);

        var query = _dbContext.Videos
            .Include(v => v.Channel)
            .AsNoTracking()
            .Where(v => v.ChannelId == channelId.Value);

        if (type.HasValue)
        {
            query = query.Where(v => v.Type == type.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var videos = await query
            .OrderByDescending(v => v.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var mappedItems = _mapper.Map<List<VideoCardDto>>(videos);
        return new PageResponse<VideoCardDto>(mappedItems, totalCount, pageNumber, pageSize);
    }

    public async Task<ChannelProfileDto> UpdateMyChannelAsync(
        Guid userId,
        UpdateChannelDto dto,
        CancellationToken cancellationToken)
    {
        var channel = await _dbContext.Channels
            .Include(c => c.User)
            .Include(c => c.Videos)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (channel == null)
        {
            throw new KeyNotFoundException("Channel for current user was not found.");
        }

        var normalizedHandle = dto.Handle.Trim().TrimStart('@').ToLowerInvariant();
        var handleTaken = await _dbContext.Channels
            .AnyAsync(c => c.Handle == normalizedHandle && c.Id != channel.Id, cancellationToken);

        if (handleTaken)
        {
            throw new InvalidOperationException($"Handle '@{normalizedHandle}' is already taken.");
        }

        channel.Name = dto.Name.Trim();
        channel.Handle = normalizedHandle;
        channel.Bio = string.IsNullOrWhiteSpace(dto.Bio) ? null : dto.Bio.Trim();
        channel.AccentColorHex = string.IsNullOrWhiteSpace(dto.AccentColorHex) ? null : dto.AccentColorHex.Trim();

        if (dto.Avatar != null && dto.Avatar.Length > 0)
        {
            _fileService.DeleteFile(channel.AvatarUrl);
            var avatarResult = await _fileService.SaveFileAsync(dto.Avatar, "avatars", cancellationToken);
            channel.AvatarUrl = avatarResult.RelativePath;
            channel.User.AvatarUrl = avatarResult.RelativePath;
        }

        if (dto.Banner != null && dto.Banner.Length > 0)
        {
            _fileService.DeleteFile(channel.BannerUrl);
            var bannerResult = await _fileService.SaveFileAsync(dto.Banner, "banners", cancellationToken);
            channel.BannerUrl = bannerResult.RelativePath;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var profileDto = _mapper.Map<ChannelProfileDto>(channel);
        profileDto.IsOwner = true;
        return profileDto;
    }

    public async Task<SubscriptionToggleResponse> ToggleSubscriptionAsync(
        Guid userId,
        Guid channelId,
        CancellationToken cancellationToken)
    {
        var channel = await _dbContext.Channels.FindAsync([channelId], cancellationToken);
        if (channel == null)
        {
            throw new KeyNotFoundException($"Channel '{channelId}' was not found.");
        }

        if (channel.UserId == userId)
        {
            throw new InvalidOperationException("You cannot subscribe to your own channel.");
        }

        var existing = await _dbContext.Subscriptions.FindAsync([userId, channelId], cancellationToken);
        bool isSubscribed;

        if (existing != null)
        {
            _dbContext.Subscriptions.Remove(existing);
            channel.SubscribersCount = Math.Max(0, channel.SubscribersCount - 1);
            isSubscribed = false;
        }
        else
        {
            _dbContext.Subscriptions.Add(new Subscription
            {
                SubscriberUserId = userId,
                ChannelId = channelId,
                SubscribedAt = DateTime.UtcNow
            });
            channel.SubscribersCount++;
            isSubscribed = true;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SubscriptionToggleResponse(channel.Id, isSubscribed, channel.SubscribersCount);
    }

    public async Task<List<ChannelSummaryDto>> GetSubscriptionsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var channels = await _dbContext.Subscriptions
            .AsNoTracking()
            .Where(s => s.SubscriberUserId == userId)
            .OrderByDescending(s => s.SubscribedAt)
            .Select(s => s.Channel)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<ChannelSummaryDto>>(channels);
    }

    private IQueryable<Channel> BuildChannelLookupQuery(string handleOrId)
    {
        if (Guid.TryParse(handleOrId, out var channelId))
        {
            return _dbContext.Channels.Where(c => c.Id == channelId);
        }

        var normalizedHandle = handleOrId.Trim().TrimStart('@').ToLowerInvariant();
        return _dbContext.Channels.Where(c => c.Handle == normalizedHandle);
    }
}
