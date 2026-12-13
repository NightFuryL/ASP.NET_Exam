using Amtlis.DTOs;
using Amtlis.DTOs.Common;

namespace Amtlis.Services.Abstract;

public interface IVideoService
{
    Task<PageResponse<VideoCardDto>> GetPagedAsync(VideoQueryParams queryParams, CancellationToken cancellationToken);
    Task<VideoDetailsDto?> GetByIdAsync(Guid videoId, Guid? currentUserId, CancellationToken cancellationToken);
    Task<VideoDetailsDto> CreateAsync(Guid userId, CreateVideoDto dto, CancellationToken cancellationToken);
    Task<VideoDetailsDto?> UpdateAsync(Guid videoId, Guid currentUserId, bool isAdmin, UpdateVideoDto dto, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid videoId, Guid currentUserId, bool isAdmin, CancellationToken cancellationToken);
    Task<VideoViewResponse?> IncrementViewAsync(Guid videoId, CancellationToken cancellationToken);
}
