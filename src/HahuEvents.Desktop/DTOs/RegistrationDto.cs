namespace HahuEvents.Desktop.DTOs;

public sealed record CreateParticipantRegistrationDto(
    string FullName,
    string Email,
    string Phone);

public sealed record UpdateAttendanceDto(string AttendanceStatus);

public sealed record RegistrationDto(
    int Id,
    int EventId,
    string ParticipantName,
    string Email,
    string Phone,
    DateTimeOffset RegistrationDate,
    string Status,
    string AttendanceStatus);
