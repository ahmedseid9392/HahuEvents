using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _repository;

    public EventService(IEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<EventResponseDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var events = await _repository.GetAllAsync(cancellationToken);

        return events
            .Select(item => MapToResponse(item.Event, item.RegistrationCount))
            .ToList();
    }

    public async Task<List<EventResponseDto>> GetByOrganizerAsync(
        int organizerId,
        CancellationToken cancellationToken)
    {
        if (organizerId <= 0)
            throw new ArgumentException("Invalid organizer ID.");

        var events = await _repository.GetByOrganizerAsync(
            organizerId,
            cancellationToken);

        return events
            .Select(item => MapToResponse(item.Event, item.RegistrationCount))
            .ToList();
    }

    public async Task<EventResponseDto?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid event ID.");

        var existingEvent = await _repository.GetByIdAsync(id);

        return existingEvent is null
            ? null
            : MapToResponse(existingEvent);
    }

    public async Task<EventResponseDto> CreateAsync(CreateEventDto dto)
    {
        ValidateEvent(dto.Title, dto.EventDate, dto.Capacity);

        if (string.IsNullOrWhiteSpace(dto.Location))
            throw new ArgumentException("Event location is required.");

        if (!await _repository.OrganizerExistsAsync(dto.OrganizerId))
            throw new ArgumentException("Invalid or inactive organizer.");

        var newEvent = new Event
        {
            Title = dto.Title.Trim(),
            Description = dto.Description,
            EventDate = dto.EventDate,
            Location = dto.Location.Trim(),
            Capacity = dto.Capacity,
            OrganizerId = dto.OrganizerId,
            Status = "Draft"
        };

        await _repository.AddAsync(newEvent);

        return MapToResponse(newEvent);
    }

    public async Task<bool> UpdateAsync(int id, UpdateEventDto dto)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid event ID.");

        var existingEvent = await _repository.GetByIdAsync(id);

        if (existingEvent == null)
            return false;

        ValidateEvent(dto.Title, dto.EventDate, dto.Capacity);

        if (string.IsNullOrWhiteSpace(dto.Location))
            throw new ArgumentException("Event location is required.");

        var validStatuses = new[] { "Draft", "Published", "Cancelled" };

        if (!validStatuses.Contains(dto.Status))
            throw new ArgumentException("Invalid event status.");

        existingEvent.Title = dto.Title.Trim();
        existingEvent.Description = dto.Description;
        existingEvent.EventDate = dto.EventDate;
        existingEvent.Location = dto.Location.Trim();
        existingEvent.Capacity = dto.Capacity;
        existingEvent.Status = dto.Status;

        await _repository.UpdateAsync(existingEvent);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid event ID.");

        var existingEvent = await _repository.GetByIdAsync(id);

        if (existingEvent == null)
            return false;

        await _repository.DeleteAsync(existingEvent);

        return true;
    }

    private static void ValidateEvent(
        string title,
        DateTime eventDate,
        int capacity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Event title is required.");

        if (eventDate <= DateTime.UtcNow)
            throw new ArgumentException("Event date must be in the future.");

        if (capacity <= 0)
            throw new ArgumentException(
                "Event capacity must be greater than zero.");
    }

    private static EventResponseDto MapToResponse(
        Event eventEntity,
        int registrationCount = 0)
    {
        return new EventResponseDto
        {
            Id = eventEntity.Id,
            Title = eventEntity.Title,
            Description = eventEntity.Description,
            EventDate = eventEntity.EventDate,
            Location = eventEntity.Location,
            Capacity = eventEntity.Capacity,
            Status = eventEntity.Status,
            OrganizerId = eventEntity.OrganizerId,
            RegistrationCount = registrationCount
        };
    }
}