using System.Security.Claims;
using Amtlis.Common.Constants;
using Amtlis.DTOs;
using Amtlis.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Amtlis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideoController : ControllerBase
{
    private readonly IVideoService _videoService;

    public VideoController(IVideoService videoService)
    {
        _videoService = videoService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged([FromQuery] VideoQueryParams queryParams, CancellationToken cancellationToken)
    {
        var result = await _videoService.GetPagedAsync(queryParams, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var video = await _videoService.GetByIdAsync(id, GetCurrentUserId(), cancellationToken);
        return video is not null ? Ok(video) : NotFound();
    }

    [HttpPost]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateVideoDto dto, CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var created = await _videoService.CreateAsync(userId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdateVideoDto dto, CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var isAdmin = User.IsInRole(AppRoles.Admin);
        var updated = await _videoService.UpdateAsync(id, userId, isAdmin, dto, cancellationToken);
        return updated is not null ? Ok(updated) : NotFound();
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var isAdmin = User.IsInRole(AppRoles.Admin);
        var deleted = await _videoService.DeleteAsync(id, userId, isAdmin, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/view")]
    public async Task<IActionResult> IncrementView(Guid id, CancellationToken cancellationToken)
    {
        var result = await _videoService.IncrementViewAsync(id, cancellationToken);
        return result is not null ? Ok(result) : NotFound();
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : null;
    }

    private Guid GetRequiredUserId()
    {
        return GetCurrentUserId() ?? throw new UnauthorizedAccessException("User identifier is missing.");
    }
}
