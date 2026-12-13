using Amtlis.Data;
using Amtlis.DTOs;
using Amtlis.DTOs.Common;
using Amtlis.Models;
using Amtlis.Services.Abstract;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Amtlis.Services;

public class VideoService : IVideoService
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly IFileService _fileService;

    public VideoService(AppDbContext dbContext, IMapper mapper, IFileService fileService)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _fileService = fileService;
    }

    public async Task<PageResponse<VideoCardDto>> GetPagedAsync(
        VideoQueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var pageNumber = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;

        var query = _dbContext.Videos
            .Include(v => v.Channel)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var search = queryParams.Search.Trim().ToLower();
            query = query.Where(v =>
                v.Title.ToLower().Contains(search) ||
                (v.Description != null && v.Description.ToLower().Contains(search)));
        }

        if (queryParams.Type.HasValue)
        {
            query = query.Where(v => v.Type == queryParams.Type.Value);
        }

        if (queryParams.ChannelId.HasValue)
        {
            query = query.Where(v => v.ChannelId == queryParams.ChannelId.Value);
        }

        query = queryParams.SortBy?.Trim().ToLowerInvariant() switch
        {
            "viewscount" or "views" => queryParams.IsSortDescending
                ? query.OrderByDescending(v => v.ViewsCount)
                : query.OrderBy(v => v.ViewsCount),
            "createdat" => queryParams.IsSortDescending
                ? query.OrderByDescending(v => v.CreatedAt)
                : query.OrderBy(v => v.CreatedAt),
            _ => queryParams.IsSortDescending
                ? query.OrderByDescending(v => v.CreatedAt)
                : query.OrderBy(v => v.CreatedAt)
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var videos = await query
            .Skip((pageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync(cancellationToken);

        var mappedItems = _mapper.Map<List<VideoCardDto>>(videos);
        return new PageResponse<VideoCardDto>(mappedItems, totalCount, pageNumber, queryParams.PageSize);
    }

    public async Task<VideoDetailsDto?> GetByIdAsync(
        Guid videoId,
        Guid? currentUserId,
        CancellationToken cancellationToken)
    {
        var video = await _dbContext.Videos
            .Include(v => v.Channel)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == videoId, cancellationToken);

        if (video == null)
        {
            return null;
        }

        var dto = _mapper.Map<VideoDetailsDto>(video);

        if (currentUserId.HasValue)
        {
            dto.IsSubscribed = await _dbContext.Subscriptions
                .AnyAsync(s => s.SubscriberUserId == currentUserId.Value && s.ChannelId == video.ChannelId, cancellationToken);
        }

        return dto;
    }

    public async Task<VideoDetailsDto> CreateAsync(
        Guid userId,
        CreateVideoDto dto,
        CancellationToken cancellationToken)
    {
        var channel = await _dbContext.Channels
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (channel == null)
        {
            throw new KeyNotFoundException("Channel for current user was not found.");
        }

        var video = _mapper.Map<Video>(dto);
        video.ChannelId = channel.Id;

        if (dto.Thumbnail != null && dto.Thumbnail.Length > 0)
        {
            var savedFile = await _fileService.SaveFileAsync(dto.Thumbnail, "thumbnails", cancellationToken);
            video.ThumbnailUrl = savedFile.RelativePath;
        }

        _dbContext.Videos.Add(video);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return (await GetByIdAsync(video.Id, userId, cancellationToken))!;
    }

    public async Task<VideoDetailsDto?> UpdateAsync(
        Guid videoId,
        Guid currentUserId,
        bool isAdmin,
        UpdateVideoDto dto,
        CancellationToken cancellationToken)
    {
        var video = await _dbContext.Videos
            .Include(v => v.Channel)
            .FirstOrDefaultAsync(v => v.Id == videoId, cancellationToken);

        if (video == null)
        {
            return null;
        }

        if (video.Channel.UserId != currentUserId && !isAdmin)
        {
            throw new UnauthorizedAccessException("You do not have permission to edit this video.");
        }

        video.Title = dto.Title.Trim();
        video.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
        video.VideoUrl = dto.VideoUrl.Trim();
        video.DurationSeconds = dto.DurationSeconds;
        video.Type = dto.Type;

        if (dto.Thumbnail != null && dto.Thumbnail.Length > 0)
        {
            _fileService.DeleteFile(video.ThumbnailUrl);
            var savedFile = await _fileService.SaveFileAsync(dto.Thumbnail, "thumbnails", cancellationToken);
            video.ThumbnailUrl = savedFile.RelativePath;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(video.Id, currentUserId, cancellationToken);
    }

    public async Task<bool> DeleteAsync(
        Guid videoId,
        Guid currentUserId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var video = await _dbContext.Videos
            .Include(v => v.Channel)
            .FirstOrDefaultAsync(v => v.Id == videoId, cancellationToken);

        if (video == null)
        {
            return false;
        }

        if (video.Channel.UserId != currentUserId && !isAdmin)
        {
            throw new UnauthorizedAccessException("You do not have permission to delete this video.");
        }

        video.IsDeleted = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<VideoViewResponse?> IncrementViewAsync(
        Guid videoId,
        CancellationToken cancellationToken)
    {
        var video = await _dbContext.Videos.FindAsync([videoId], cancellationToken);
        if (video == null)
        {
            return null;
        }

        video.ViewsCount++;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new VideoViewResponse(video.Id, video.ViewsCount);
    }
}
