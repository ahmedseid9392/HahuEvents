using HahuEvents.BusinessApi.DTOs;
using HahuEvents.BusinessApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HahuEvents.BusinessApi.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Administrator")]
[Route("api/admin")]
public sealed class AdminController : ControllerBase
{
    private readonly AdminDashboardService _adminDashboardService;

    public AdminController(AdminDashboardService adminDashboardService)
    {
        _adminDashboardService = adminDashboardService;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(AdminDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdminDashboardDto>> GetDashboard(
        CancellationToken cancellationToken)
    {
        return Ok(await _adminDashboardService.GetDashboardAsync(cancellationToken));
    }

    [HttpGet("organizers")]
    [ProducesResponseType(typeof(List<AdminOrganizerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AdminOrganizerDto>>> GetOrganizers(
        CancellationToken cancellationToken)
    {
        return Ok(await _adminDashboardService.GetOrganizersAsync(cancellationToken));
    }
}
