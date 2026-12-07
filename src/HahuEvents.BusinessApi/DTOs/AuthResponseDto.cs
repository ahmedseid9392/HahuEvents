namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Authentication result containing user details and a bearer access token.</summary>
public sealed record AuthResponseDto(
    AuthenticatedUserDto User,
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt);
