namespace HahuEvents.Desktop.DTOs;

public sealed record EventReportDto(
    int EventId,
    string EventTitle,
    string OrganizerName,
    DateTime EventDate,
    string Status,
    int Capacity,
    int Registrations,
    int Present,
    int Absent,
    int NotMarked,
    double AttendanceRate);
