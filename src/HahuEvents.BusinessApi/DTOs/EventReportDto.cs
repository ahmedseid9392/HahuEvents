namespace HahuEvents.BusinessApi.DTOs;

/// <summary>Registration and attendance totals for a single event.</summary>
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
