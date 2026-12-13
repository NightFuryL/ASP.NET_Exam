namespace Amtlis.DTOs;

public record RegisterRequest(
    string Email,
    string Password,
    string DisplayName,
    string? ChannelHandle = null
);

public record LoginRequest(
    string Email,
    string Password
);

public record AuthResponse(
    string Token,
    string Email,
    string DisplayName,
    string Role,
    string ChannelHandle
);

public record CurrentUserDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Role,
    string? AvatarUrl,
    Guid ChannelId,
    string ChannelName,
    string ChannelHandle
);
