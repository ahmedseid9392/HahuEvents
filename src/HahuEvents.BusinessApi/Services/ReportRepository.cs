using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HahuEvents.BusinessApi.Services;

public sealed class ReportRepository : IReportRepository
{
    private readonly AppDbContext _context;

    public ReportRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<EventReportRow>> GetEventReportRowsAsync(
        int? organizerId,
        CancellationToken cancellationToken)
    {
        var events = _context.Events.AsNoTracking();

        if (organizerId is not null)
            events = events.Where(item => item.OrganizerId == organizerId);

        return events
            .OrderBy(item => item.EventDate)
            .Select(item => new EventReportRow(
                item.Id,
                item.Title,
                item.Organizer.FullName,
                item.EventDate,
                item.Status,
                item.Capacity,
                item.Registrations.Count,
                item.Registrations.Count(
                    registration => registration.AttendanceStatus == "Present"),
                item.Registrations.Count(
                    registration => registration.AttendanceStatus == "Absent"),
                item.Registrations.Count(
                    registration => registration.AttendanceStatus == "NotMarked")))
            .ToListAsync(cancellationToken);
    }
}
