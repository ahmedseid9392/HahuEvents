using System.Security.Claims;
using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HahuEvents.BusinessApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    // GET: api/events
    [HttpGet]
    public async Task<ActionResult<List<EventResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var events = await _eventService.GetAllAsync(cancellationToken);
        return Ok(events);
    }

    /// <summary>Returns events created by the authenticated organizer.</summary>
    [Authorize(Roles = "Organizer")]
    [HttpGet("mine")]
    [ProducesResponseType(typeof(List<EventResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<EventResponseDto>>> GetMine(
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var organizerId))
        {
            return Unauthorized();
        }

        var events = await _eventService.GetByOrganizerAsync(
            organizerId,
            cancellationToken);
        return Ok(events);
    }

    // GET: api/events/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventResponseDto>> GetById(int id)
    {
        var eventDto = await _eventService.GetByIdAsync(id);

        if (eventDto == null)
            return NotFound(new { message = "Event not found." });

        return Ok(eventDto);
    }

    // POST: api/events
    [HttpPost]
    public async Task<ActionResult<EventResponseDto>> Create(
        CreateEventDto dto)
    {
        var createdEvent = await _eventService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdEvent.Id },
            createdEvent);
    }

    // PUT: api/events/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateEventDto dto)
    {
        var updated = await _eventService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound(new { message = "Event not found." });

        return NoContent();
    }

    // DELETE: api/events/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _eventService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Event not found." });

        return NoContent();
    }
}