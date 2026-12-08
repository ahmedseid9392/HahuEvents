namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Public identity and role information for an authenticated user.</summary>
public sealed record AuthenticatedUserDto(
    int Id,
    string FullName,
    string Username,
    string Role);
