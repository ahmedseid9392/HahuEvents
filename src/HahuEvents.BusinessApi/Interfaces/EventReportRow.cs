namespace HahuEvents.BusinessApi.Interfaces;

public sealed record EventReportRow(
    int EventId,
    string EventTitle,
    string OrganizerName,
    DateTime EventDate,
    string Status,
    int Capacity,
    int Registrations,
    int Present,
    int Absent,
    int NotMarked);
