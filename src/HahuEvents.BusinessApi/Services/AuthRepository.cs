using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Context;
using HahuEvents.Data.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HahuEvents.BusinessApi.Services;

public sealed class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<AuthRepository> _logger;

    public AuthRepository(
        AppDbContext context,
        ILogger<AuthRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = username.ToUpperInvariant();

        return _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Username.ToUpper() == normalizedUsername,
                cancellationToken);
    }

    public Task<bool> UsernameExistsAsync(
        string username,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = username.ToUpperInvariant();

        return _context.Users.AnyAsync(
            user => user.Username.ToUpper() == normalizedUsername,
            cancellationToken);
    }

    public async Task<bool> AddAsync(
        User user,
        CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user, cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException exception)
            when (exception.GetBaseException() is SqlException
            {
                Number: 2601 or 2627
            })
        {
            _logger.LogWarning("Organizer registration rejected for a duplicate username.");
            return false;
        }
    }

    public async Task UpdateAsync(
        User user,
        CancellationToken cancellationToken)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
