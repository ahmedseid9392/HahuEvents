using System.ComponentModel.DataAnnotations;

namespace HahuEvents.BusinessApi.DTOs;

/// <summary>The attendance status to apply to a registration.</summary>
public sealed record UpdateAttendanceRequestDto
{
    [Required, StringLength(20)]
    public required string AttendanceStatus { get; init; }
}
