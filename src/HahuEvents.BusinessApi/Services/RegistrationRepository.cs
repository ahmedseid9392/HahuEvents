using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Context;
using HahuEvents.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace HahuEvents.BusinessApi.Services;

public sealed class RegistrationRepository : IRegistrationRepository
{
    private readonly AppDbContext _context;

    public RegistrationRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<Event?> GetEventForOrganizerAsync(
        int eventId,
        int organizerId,
        CancellationToken cancellationToken)
    {
        return _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(
                item => item.Id == eventId && item.OrganizerId == organizerId,
                cancellationToken);
    }

    public Task<List<Registration>> GetForEventAsync(
        int eventId,
        CancellationToken cancellationToken)
    {
        return _context.Registrations
            .AsNoTracking()
            .Where(item => item.EventId == eventId)
            .Include(item => item.Participant)
            .OrderByDescending(item => item.RegistrationDate)
            .ToListAsync(cancellationToken);
    }

    public Task<Participant?> GetParticipantByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.ToUpperInvariant();

        return _context.Participants.FirstOrDefaultAsync(
            participant => participant.Email.ToUpper() == normalizedEmail,
            cancellationToken);
    }

    public Task<bool> RegistrationExistsAsync(
        int eventId,
        int participantId,
        CancellationToken cancellationToken)
    {
        return _context.Registrations.AnyAsync(
            item => item.EventId == eventId &&
                    item.ParticipantId == participantId,
            cancellationToken);
    }

    public Task<int> GetRegistrationCountAsync(
        int eventId,
        CancellationToken cancellationToken)
    {
        return _context.Registrations.CountAsync(
            item => item.EventId == eventId,
            cancellationToken);
    }

    public Task<Registration?> GetRegistrationAsync(
        int eventId,
        int registrationId,
        CancellationToken cancellationToken)
    {
        return _context.Registrations
            .Include(item => item.Participant)
            .FirstOrDefaultAsync(
                item => item.Id == registrationId && item.EventId == eventId,
                cancellationToken);
    }

    public async Task AddAsync(
        Registration registration,
        CancellationToken cancellationToken)
    {
        await _context.Registrations.AddAsync(registration, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
