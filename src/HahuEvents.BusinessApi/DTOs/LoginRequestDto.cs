using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Credentials used to authenticate an account.</summary>
public sealed record LoginRequestDto
{
    [Required, StringLength(50)]
    public required string Username { get; init; }

    [Required, StringLength(128)]
    public required string Password { get; init; }
}
