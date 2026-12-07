using HahuEvents.BusinessApi.DTOs;

namespace HahuEvents.BusinessApi.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterOrganizerAsync(
        RegisterOrganizerRequestDto request,
        CancellationToken cancellationToken);

    Task<AuthResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken);
}
