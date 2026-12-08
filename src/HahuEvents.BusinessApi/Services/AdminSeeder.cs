using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace HahuEvents.BusinessApi.Services;

public sealed class AdminSeeder
{
    private readonly IAuthRepository _repository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        IAuthRepository repository,
        IPasswordHasher<User> passwordHasher,
        ILogger<AdminSeeder> logger)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(
        string fullName,
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        fullName = fullName.Trim();
        username = username.Trim();

        if (fullName.Length is < 2 or > 120 ||
            username.Length is < 3 or > 50 ||
            password.Length is < 8 or > 128)
        {
            throw new InvalidOperationException(
                "Admin seed values must have a 2-120 character full name, " +
                "a 3-50 character username, and an 8-128 character password.");
        }

        if (await _repository.UsernameExistsAsync(username, cancellationToken))
        {
            _logger.LogInformation(
                "Admin seed skipped because the configured username already exists.");
            return;
        }

        var administrator = new User
        {
            FullName = fullName,
            Username = username,
            Role = "Administrator",
            IsActive = true
        };
        administrator.PasswordHash = _passwordHasher.HashPassword(
            administrator,
            password);

        if (await _repository.AddAsync(administrator, cancellationToken))
        {
            _logger.LogInformation("Configured administrator account seeded.");
        }
    }
}
