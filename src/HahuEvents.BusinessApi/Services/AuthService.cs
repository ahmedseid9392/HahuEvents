using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HahuEvents.BusinessApi.Configuration;
using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using HahuEvents.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HahuEvents.BusinessApi.Services;

public sealed class AuthService : IAuthService
{
    private readonly IAuthRepository _repository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IAuthRepository repository,
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<AuthResponseDto?> RegisterOrganizerAsync(
        RegisterOrganizerRequestDto request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();

        if (await _repository.UsernameExistsAsync(username, cancellationToken))
            return null;

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Username = username,
            Role = "Organizer",
            IsActive = true
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        if (!await _repository.AddAsync(user, cancellationToken))
            return null;

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var user = await _repository.GetByUsernameAsync(
            request.Username.Trim(),
            cancellationToken);

        if (user is null || !user.IsActive)
            return null;

        var verification = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return null;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _repository.UpdateAsync(user, cancellationToken);
        }

        return CreateAuthResponse(user);
    }

    private AuthResponseDto CreateAuthResponse(User user)
    {
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(_jwtOptions.AccessTokenMinutes);
        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim("username", user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto(
            new AuthenticatedUserDto(
                user.Id,
                user.FullName,
                user.Username,
                user.Role),
            accessToken,
            "Bearer",
            expiresAt);
    }
}
