using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;

namespace HahuEvents.BusinessApi.Services;

public sealed class ReportService : IReportService
{
    private readonly IReportRepository _repository;

    public ReportService(IReportRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<EventReportDto>> GetOrganizerReportAsync(
        int organizerId,
        CancellationToken cancellationToken)
    {
        if (organizerId <= 0)
            throw new ArgumentException("Invalid organizer ID.");

        var rows = await _repository.GetEventReportRowsAsync(
            organizerId,
            cancellationToken);

        return rows.Select(MapToResponse).ToList();
    }

    public async Task<IReadOnlyList<EventReportDto>> GetSystemReportAsync(
        CancellationToken cancellationToken)
    {
        var rows = await _repository.GetEventReportRowsAsync(
            null,
            cancellationToken);

        return rows.Select(MapToResponse).ToList();
    }

    private static EventReportDto MapToResponse(EventReportRow row)
    {
        return new EventReportDto(
            row.EventId,
            row.EventTitle,
            row.OrganizerName,
            row.EventDate,
            row.Status,
            row.Capacity,
            row.Registrations,
            row.Present,
            row.Absent,
            row.NotMarked,
            row.Registrations == 0
                ? 0
                : Math.Round(row.Present * 100.0 / row.Registrations, 1));
    }
}
