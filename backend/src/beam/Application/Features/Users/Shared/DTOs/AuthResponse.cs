namespace Beam.Application.Features.Users.Shared.DTOs;

internal record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpirationTime,
    string RefreshToken,
    DateTime RefreshTokenExpirationTime,
    UserInfo User
);

internal record UserInfo(
    string Id,
    string Role,
    string Firstname,
    string Lastname,
    string Email,
    bool EmailConfirmed,
    bool IsProfileCompleted
);
