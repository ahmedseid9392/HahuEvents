using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Interfaces.Services;

public interface IEventService
{
    Task<List<Event>> GetAllAsync();

    Task<Event?> GetByIdAsync(int id);

    Task<Event> CreateAsync(Event newEvent);

    Task<bool> UpdateAsync(int id, Event updatedEvent);

    Task<bool> DeleteAsync(int id);
}