using System.Security.Claims;
using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HahuEvents.BusinessApi.Controllers;

[ApiController]
[Authorize(Roles = "Organizer")]
[Route("api/events/{eventId:int}/registrations")]
public sealed class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    /// <summary>Lists participants registered for an event owned by the organizer.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RegistrationResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<RegistrationResponseDto>>> GetForEvent(
        int eventId,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizerId(out var organizerId))
            return Unauthorized();

        var registrations = await _registrationService.GetForEventAsync(
            eventId,
            organizerId,
            cancellationToken);

        return registrations is null ? NotFound() : Ok(registrations);
    }

    /// <summary>Registers a participant for an event owned by the organizer.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RegistrationResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistrationResponseDto>> Register(
        int eventId,
        CreateParticipantRegistrationRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizerId(out var organizerId))
            return Unauthorized();

        var result = await _registrationService.RegisterAsync(
            eventId,
            organizerId,
            request,
            cancellationToken);

        if (result.Failure is RegistrationFailure.EventNotFound)
            return NotFound();

        if (result.Failure is RegistrationFailure failure)
        {
            var title = failure switch
            {
                RegistrationFailure.EventCancelled => "Cancelled events cannot accept registrations.",
                RegistrationFailure.EventFull => "The event has reached its capacity.",
                RegistrationFailure.AlreadyRegistered => "This participant is already registered for the event.",
                _ => "The participant could not be registered."
            };

            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = title
            });
        }

        return CreatedAtAction(
            nameof(GetForEvent),
            new { eventId },
            result.Registration);
    }

    /// <summary>Marks the attendance status of a registered participant.</summary>
    [HttpPatch("{registrationId:int}/attendance")]
    [ProducesResponseType(typeof(RegistrationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistrationResponseDto>> UpdateAttendance(
        int eventId,
        int registrationId,
        UpdateAttendanceRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetOrganizerId(out var organizerId))
            return Unauthorized();

        var registration = await _registrationService.UpdateAttendanceAsync(
            eventId,
            organizerId,
            registrationId,
            request.AttendanceStatus,
            cancellationToken);

        return registration is null ? NotFound() : Ok(registration);
    }

    private bool TryGetOrganizerId(out int organizerId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out organizerId);
    }
}
