using Azure;
using HahuEvents.Data.Entities;

namespace HahuEvents.BusinessApi.Interfaces;

//This interface defines which database 
//    operations are available without exposing EF Core 
//    implementation details to the Service Layer.
public interface IEventRepository
{
    Task<List<(Event Event, int RegistrationCount)>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<List<(Event Event, int RegistrationCount)>> GetByOrganizerAsync(
        int organizerId,
        CancellationToken cancellationToken);

    Task<Event?> GetByIdAsync(int id);

    Task AddAsync(Event newEvent);

    Task UpdateAsync(Event existingEvent);

    Task DeleteAsync(Event existingEvent);

    Task<bool> ExistsAsync(int id);
    Task<bool> OrganizerExistsAsync(int organizerId);
}