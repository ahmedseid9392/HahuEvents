namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Participant registration details returned by the API.</summary>
public sealed record RegistrationResponseDto(
    int Id,
    int EventId,
    string ParticipantName,
    string Email,
    string Phone,
    DateTimeOffset RegistrationDate,
    string Status,
    string AttendanceStatus);
