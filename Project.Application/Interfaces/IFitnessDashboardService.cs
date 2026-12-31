using Project.Application.DTOs.Fitness;

namespace Project.Application.Interfaces;

/// <summary>
/// Provides fitness dashboard data for an authenticated user.
/// </summary>
public interface IFitnessDashboardService
{
    Task<FitnessDashboardResponseDto> GetDashboardAsync(Guid userId, CancellationToken cancellationToken = default);
}
