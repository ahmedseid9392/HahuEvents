using HahuEvents.BusinessApi.DTOs;
using HahuEvents.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace HahuEvents.BusinessApi.Services;

public sealed class AdminDashboardService
{
    private readonly AppDbContext _context;

    public AdminDashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(
        CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var dashboardEvents = await _context.Events
            .AsNoTracking()
            .Where(item => item.Status == "Published" || item.EventDate >= now)
            .OrderBy(item => item.EventDate)
            .Select(item => new EventResponseDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                EventDate = item.EventDate,
                Location = item.Location,
                Capacity = item.Capacity,
                Status = item.Status,
                OrganizerId = item.OrganizerId,
                RegistrationCount = item.Registrations.Count
            })
            .ToListAsync(cancellationToken);

        return new AdminDashboardDto
        {
            TotalEvents = await _context.Events.CountAsync(cancellationToken),
            TotalOrganizers = await _context.Users.CountAsync(
                item => item.Role == "Organizer",
                cancellationToken),
            TotalParticipants = await _context.Participants.CountAsync(cancellationToken),
            TotalRegistrations = await _context.Registrations.CountAsync(cancellationToken),
            UpcomingAndPublishedEvents = dashboardEvents
        };
    }

    public async Task<List<AdminOrganizerDto>> GetOrganizersAsync(
        CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(item => item.Role == "Organizer")
            .OrderBy(item => item.FullName)
            .Select(item => new AdminOrganizerDto
            {
                Id = item.Id,
                FullName = item.FullName,
                Username = item.Username,
                IsActive = item.IsActive,
                CreatedAt = item.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminOrganizerDto?> UpdateOrganizerStatusAsync(
        int organizerId,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var organizer = await _context.Users.FirstOrDefaultAsync(
            item => item.Id == organizerId && item.Role == "Organizer",
            cancellationToken);

        if (organizer is null)
            return null;

        organizer.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);

        return new AdminOrganizerDto
        {
            Id = organizer.Id,
            FullName = organizer.FullName,
            Username = organizer.Username,
            IsActive = organizer.IsActive,
            CreatedAt = organizer.CreatedAt
        };
    }
}
