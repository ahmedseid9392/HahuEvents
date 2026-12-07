using HahuEvents.BusinessApi.DTOs;

namespace HahuEvents.BusinessApi.Interfaces;

public interface IEventService
{
    Task<List<EventResponseDto>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<List<EventResponseDto>> GetByOrganizerAsync(
        int organizerId,
        CancellationToken cancellationToken);

    Task<EventResponseDto?> GetByIdAsync(int id);

    Task<EventResponseDto> CreateAsync(CreateEventDto dto);

    Task<bool> UpdateAsync(int id, UpdateEventDto dto);

    Task<bool> DeleteAsync(int id);
}