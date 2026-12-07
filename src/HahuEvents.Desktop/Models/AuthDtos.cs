namespace HahuEvents.Desktop.Models;

public sealed record LoginRequestDto(string Username, string Password);

public sealed record RegisterOrganizerRequestDto(
    string FullName,
    string Username,
    string Password);

public sealed record AuthenticatedUserDto(
    int Id,
    string FullName,
    string Username,
    string Role);

public sealed record AuthResponseDto(
    AuthenticatedUserDto User,
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAt);

internal sealed record ApiProblemDetails(string? Title, string? Detail);
