using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Context;
using HahuEvents.Data.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HahuEvents.BusinessApi.Services;

public class EventRepository : IEventRepository
{
    //This means the repository does not create database connections manually.EF Core 
    //    manages the context through dependency injection.
    private readonly AppDbContext _context;

    public EventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetAllAsync()
    {
        return await _context.Events
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Event newEvent)
    {
        await _context.Events.AddAsync(newEvent);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Event existingEvent)
    {
        _context.Events.Update(existingEvent);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event existingEvent)
    {
        _context.Events.Remove(existingEvent);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Events.AnyAsync(e => e.Id == id);
    }

    public async Task<bool> OrganizerExistsAsync(int organizerId)
    {
        return await _context.Users.AnyAsync(u =>
            u.Id == organizerId &&
            u.Role == "Organizer" &&
            u.IsActive);
    }
}