using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Participant details required to register for an event.</summary>
public sealed record CreateParticipantRegistrationRequestDto
{
    [Required, StringLength(120, MinimumLength = 2)]
    public required string FullName { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    [StringLength(32)]
    public string Phone { get; init; } = string.Empty;
}
