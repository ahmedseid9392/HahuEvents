using HahuEvents.BusinessApi.DTOs;

namespace HahuEvents.BusinessApi.Interfaces;

public interface IReportService
{
    Task<IReadOnlyList<EventReportDto>> GetOrganizerReportAsync(
        int organizerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EventReportDto>> GetSystemReportAsync(
        CancellationToken cancellationToken);
}
