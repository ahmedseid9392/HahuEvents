namespace HahuEvents.BusinessApi.Interfaces;

public interface IReportRepository
{
    Task<List<EventReportRow>> GetEventReportRowsAsync(
        int? organizerId,
        CancellationToken cancellationToken);
}
