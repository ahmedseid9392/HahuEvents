using System.Security.Claims;
using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HahuEvents.BusinessApi.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public sealed class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Returns registration and attendance totals for the organizer's events.</summary>
    [Authorize(Roles = "Organizer")]
    [HttpGet("mine")]
    [ProducesResponseType(typeof(IReadOnlyList<EventReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<EventReportDto>>> GetMine(
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var organizerId))
        {
            return Unauthorized();
        }

        var report = await _reportService.GetOrganizerReportAsync(
            organizerId,
            cancellationToken);
        return Ok(report);
    }

    /// <summary>Returns system-wide registration and attendance totals.</summary>
    [Authorize(Roles = "Admin,Administrator")]
    [HttpGet("system")]
    [ProducesResponseType(typeof(IReadOnlyList<EventReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<EventReportDto>>> GetSystem(
        CancellationToken cancellationToken)
    {
        var report = await _reportService.GetSystemReportAsync(cancellationToken);
        return Ok(report);
    }
}
