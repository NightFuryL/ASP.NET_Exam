using System.Security.Claims;
using System.Text.RegularExpressions;
using Amtlis.Common.Constants;
using Amtlis.Data;
using Amtlis.DTOs;
using Amtlis.Models;
using Amtlis.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Amtlis.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService jwtTokenService,
        ILogger<AuthController> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            return Conflict(new { Message = "User with this email already exists." });
        }

        string handle;
        if (!string.IsNullOrWhiteSpace(request.ChannelHandle))
        {
            handle = request.ChannelHandle.Trim().TrimStart('@').ToLowerInvariant();
            var handleTaken = await _dbContext.Channels.AnyAsync(c => c.Handle == handle, cancellationToken);
            if (handleTaken)
            {
                return Conflict(new { Message = $"Channel handle '@{handle}' is already taken." });
            }
        }
        else
        {
            handle = await GenerateUniqueHandleAsync(request.DisplayName, cancellationToken);
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            DisplayName = request.DisplayName.Trim(),
            Role = AppRoles.User,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        var channel = new Channel
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Name = user.DisplayName,
            Handle = handle,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Users.Add(user);
        _dbContext.Channels.Add(channel);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.CreateToken(user);
        _logger.LogInformation("User {Email} registered with channel @{Handle}", user.Email, channel.Handle);

        return Ok(new AuthResponse(token, user.Email, user.DisplayName, user.Role, channel.Handle));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(u => u.Channel)
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user == null)
        {
            return Unauthorized(new { Message = "Invalid email or password." });
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt for {Email}", normalizedEmail);
            return Unauthorized(new { Message = "Invalid email or password." });
        }

        var token = _jwtTokenService.CreateToken(user);
        var channelHandle = user.Channel?.Handle ?? string.Empty;

        return Ok(new AuthResponse(token, user.Email, user.DisplayName, user.Role, channelHandle));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        var currentUser = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new CurrentUserDto(
                u.Id,
                u.Email,
                u.DisplayName,
                u.Role,
                u.AvatarUrl,
                u.Channel != null ? u.Channel.Id : Guid.Empty,
                u.Channel != null ? u.Channel.Name : string.Empty,
                u.Channel != null ? u.Channel.Handle : string.Empty))
            .FirstOrDefaultAsync(cancellationToken);

        return currentUser is not null ? Ok(currentUser) : NotFound();
    }

    private async Task<string> GenerateUniqueHandleAsync(string displayName, CancellationToken cancellationToken)
    {
        var baseHandle = Regex.Replace(displayName.Trim().ToLowerInvariant(), "[^a-z0-9_.-]", "");
        if (string.IsNullOrWhiteSpace(baseHandle))
        {
            baseHandle = "user";
        }

        if (baseHandle.Length > 40)
        {
            baseHandle = baseHandle[..40];
        }

        var candidate = baseHandle;
        while (await _dbContext.Channels.AnyAsync(c => c.Handle == candidate, cancellationToken))
        {
            candidate = $"{baseHandle}_{Guid.NewGuid().ToString("N")[..6]}";
        }

        return candidate;
    }
}
