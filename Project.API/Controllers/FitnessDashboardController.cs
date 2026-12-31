using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.DTOs.Fitness;
using Project.Application.Interfaces;

namespace Project.API.Controllers;

[ApiController]
[Authorize]
[Route("api/fitness")]
public class FitnessDashboardController : ControllerBase
{
    private readonly IFitnessDashboardService _dashboardService;

    public FitnessDashboardController(IFitnessDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(FitnessDashboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FitnessDashboardResponseDto>> GetDashboard(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Invalid or missing user token." });
        }

        var dashboard = await _dashboardService.GetDashboardAsync(userId, cancellationToken);
        return Ok(dashboard);
    }
}
