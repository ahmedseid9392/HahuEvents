using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Interfaces;

public interface IRegistrationRepository
{
    Task<Event?> GetEventForOrganizerAsync(
        int eventId,
        int organizerId,
        CancellationToken cancellationToken);

    Task<List<Registration>> GetForEventAsync(
        int eventId,
        CancellationToken cancellationToken);

    Task<Participant?> GetParticipantByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task<bool> RegistrationExistsAsync(
        int eventId,
        int participantId,
        CancellationToken cancellationToken);

    Task<int> GetRegistrationCountAsync(
        int eventId,
        CancellationToken cancellationToken);

    Task<Registration?> GetRegistrationAsync(
        int eventId,
        int registrationId,
        CancellationToken cancellationToken);

    Task AddAsync(
        Registration registration,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
