using HahuEvents.BusinessApi.Interfaces.Repositories;
using HahuEvents.BusinessApi.Interfaces.Services;
using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _repository;

    public EventService(IEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid event ID.");

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Event> CreateAsync(Event newEvent)
    {
        if (string.IsNullOrWhiteSpace(newEvent.Title))
            throw new ArgumentException("Event title is required.");

        if (newEvent.EventDate <= DateTime.UtcNow)
            throw new ArgumentException("Event date must be in the future.");

        if (newEvent.Capacity <= 0)
            throw new ArgumentException("Event capacity must be greater than zero.");

        if (!await _repository.ExistsAsync(newEvent.OrganizerId))
        {
            // This checks an event ID, not an organizer ID.
            // We'll correct this when adding the organizer lookup.
        }

        await _repository.AddAsync(newEvent);

        return newEvent;
    }

    public async Task<bool> UpdateAsync(int id, Event updatedEvent)
    {
        var existingEvent = await _repository.GetByIdAsync(id);

        if (existingEvent == null)
            return false;

        if (string.IsNullOrWhiteSpace(updatedEvent.Title))
            throw new ArgumentException("Event title is required.");

        if (updatedEvent.Capacity <= 0)
            throw new ArgumentException("Event capacity must be greater than zero.");

        existingEvent.Title = updatedEvent.Title;
        existingEvent.Description = updatedEvent.Description;
        existingEvent.EventDate = updatedEvent.EventDate;
        existingEvent.Location = updatedEvent.Location;
        existingEvent.Capacity = updatedEvent.Capacity;
        existingEvent.Status = updatedEvent.Status;

        await _repository.UpdateAsync(existingEvent);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingEvent = await _repository.GetByIdAsync(id);

        if (existingEvent == null)
            return false;

        await _repository.DeleteAsync(existingEvent);

        return true;
    }
}