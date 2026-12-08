using HahuEvents.BusinessApi.DTOs;

namespace HahuEvents.BusinessApi.Interfaces;

public interface IRegistrationService
{
    Task<IReadOnlyList<RegistrationResponseDto>?> GetForEventAsync(
        int eventId,
        int organizerId,
        CancellationToken cancellationToken);

    Task<RegistrationCreateResult> RegisterAsync(
        int eventId,
        int organizerId,
        CreateParticipantRegistrationRequestDto request,
        CancellationToken cancellationToken);
}
