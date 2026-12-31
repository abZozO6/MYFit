using Project.Application.DTOs.Fitness;
using Project.Application.Exceptions;
using Project.Application.Interfaces;

namespace Project.Application.Services;

/// <summary>
/// Builds fitness dashboard metrics and activity summaries for the authenticated user.
/// </summary>
public class FitnessDashboardService : IFitnessDashboardService
{
    private readonly IUserRepository _userRepository;

    public FitnessDashboardService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<FitnessDashboardResponseDto> GetDashboardAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedException("User not found or unauthorized.");
        }

        var today = DateTime.UtcNow.Date;

        return new FitnessDashboardResponseDto
        {
            FullName = user.FullName,
            DailyActivity = new DailyActivityDto
            {
                Steps = 8420,
                CaloriesBurned = 540,
                ActiveMinutes = 52,
                DailyGoalPercent = 84
            },
            WorkoutPlans = new List<WorkoutPlanDto>
            {
                new()
                {
                    Id = 1,
                    Title = "Upper Body Strength",
                    FocusArea = "Chest, Shoulders & Back",
                    DurationMinutes = 45,
                    Completed = true
                },
                new()
                {
                    Id = 2,
                    Title = "HIIT Cardio Burn",
                    FocusArea = "Conditioning & Endurance",
                    DurationMinutes = 30,
                    Completed = false
                },
                new()
                {
                    Id = 3,
                    Title = "Core & Mobility Flow",
                    FocusArea = "Core Stability & Recovery",
                    DurationMinutes = 25,
                    Completed = false
                }
            },
            WeightTracking = new WeightTrackingDto
            {
                CurrentWeightKg = 76.4,
                TargetWeightKg = 74.0,
                History = new List<WeightHistoryPointDto>
                {
                    new() { Date = today.AddDays(-28).ToString("yyyy-MM-dd"), WeightKg = 78.2 },
                    new() { Date = today.AddDays(-21).ToString("yyyy-MM-dd"), WeightKg = 77.8 },
                    new() { Date = today.AddDays(-14).ToString("yyyy-MM-dd"), WeightKg = 77.3 },
                    new() { Date = today.AddDays(-7).ToString("yyyy-MM-dd"), WeightKg = 76.9 },
                    new() { Date = today.ToString("yyyy-MM-dd"), WeightKg = 76.4 }
                }
            },
            ExerciseHistory = new List<ExerciseHistoryItemDto>
            {
                new()
                {
                    Date = today.ToString("yyyy-MM-dd"),
                    ExerciseName = "Upper Body Strength",
                    DurationMinutes = 45,
                    CaloriesBurned = 320
                },
                new()
                {
                    Date = today.AddDays(-1).ToString("yyyy-MM-dd"),
                    ExerciseName = "5K Tempo Run",
                    DurationMinutes = 28,
                    CaloriesBurned = 310
                },
                new()
                {
                    Date = today.AddDays(-2).ToString("yyyy-MM-dd"),
                    ExerciseName = "Cycling Intervals",
                    DurationMinutes = 40,
                    CaloriesBurned = 380
                }
            }
        };
    }
}
