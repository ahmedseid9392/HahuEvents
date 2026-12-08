using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Details required to register an organizer account.</summary>
public sealed record RegisterOrganizerRequestDto
{
    [Required, StringLength(120, MinimumLength = 2)]
    public required string FullName { get; init; }

    [Required, StringLength(50, MinimumLength = 3)]
    public required string Username { get; init; }

    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}
