using Amtlis.DTOs.Common;

namespace Amtlis.Services.Abstract;

public interface IFileService
{
    Task<FileResponseDto> SaveFileAsync(IFormFile file, string subFolder, CancellationToken cancellationToken = default);
    void DeleteFile(string? relativePath);
}
