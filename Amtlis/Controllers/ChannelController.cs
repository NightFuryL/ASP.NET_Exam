using System.Security.Claims;
using Amtlis.DTOs;
using Amtlis.Models.Enums;
using Amtlis.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Amtlis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChannelController : ControllerBase
{
    private readonly IChannelService _channelService;

    public ChannelController(IChannelService channelService)
    {
        _channelService = channelService;
    }

    [HttpGet("{handleOrId}")]
    public async Task<IActionResult> GetProfile(string handleOrId, CancellationToken cancellationToken)
    {
        var profile = await _channelService.GetProfileAsync(handleOrId, GetCurrentUserId(), cancellationToken);
        return profile is not null ? Ok(profile) : NotFound();
    }

    [HttpGet("{handleOrId}/videos")]
    public async Task<IActionResult> GetChannelVideos(
        string handleOrId,
        [FromQuery] VideoType? type,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var videos = await _channelService.GetChannelVideosAsync(handleOrId, type, pageNumber, pageSize, cancellationToken);
        return videos is not null ? Ok(videos) : NotFound();
    }

    [HttpPut("me")]
    [Authorize]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateMyChannel([FromForm] UpdateChannelDto dto, CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var updated = await _channelService.UpdateMyChannelAsync(userId, dto, cancellationToken);
        return Ok(updated);
    }

    [HttpPost("{channelId:guid}/subscribe")]
    [Authorize]
    public async Task<IActionResult> ToggleSubscription(Guid channelId, CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var result = await _channelService.ToggleSubscriptionAsync(userId, channelId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("subscriptions")]
    [Authorize]
    public async Task<IActionResult> GetSubscriptions(CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        var subscriptions = await _channelService.GetSubscriptionsAsync(userId, cancellationToken);
        return Ok(subscriptions);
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
