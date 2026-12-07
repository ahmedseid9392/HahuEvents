using System.Security.Claims;
using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HahuEvents.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registers a new organizer and returns an access token.</summary>
    [HttpPost("organizers/register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> RegisterOrganizer(
        RegisterOrganizerRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.RegisterOrganizerAsync(
            request,
            cancellationToken);

        if (response is null)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Username already exists."
            });
        }

        return CreatedAtAction(nameof(GetCurrentUser), response);
    }

    /// <summary>Authenticates a user and returns an access token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> Login(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);

        if (response is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid username or password."
            });
        }

        return Ok(response);
    }

    /// <summary>Returns the identity and role from the supplied access token.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthenticatedUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthenticatedUserDto> GetCurrentUser()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var fullName = User.FindFirstValue(ClaimTypes.Name);
        var username = User.FindFirstValue("username");
        var role = User.FindFirstValue(ClaimTypes.Role);

        if (!int.TryParse(id, out var userId) ||
            fullName is null ||
            username is null ||
            role is null)
        {
            return Unauthorized();
        }

        return Ok(new AuthenticatedUserDto(userId, fullName, username, role));
    }
}
