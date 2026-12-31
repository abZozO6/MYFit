namespace Project.Application.DTOs.Fitness;

/// <summary>
/// Aggregated fitness dashboard payload for an authenticated user.
/// </summary>
public class FitnessDashboardResponseDto
{
    public string FullName { get; set; } = string.Empty;
    public DailyActivityDto DailyActivity { get; set; } = new();
    public List<WorkoutPlanDto> WorkoutPlans { get; set; } = new();
    public WeightTrackingDto WeightTracking { get; set; } = new();
    public List<ExerciseHistoryItemDto> ExerciseHistory { get; set; } = new();
}

public class DailyActivityDto
{
    public int Steps { get; set; }
    public int CaloriesBurned { get; set; }
    public int ActiveMinutes { get; set; }
    public int DailyGoalPercent { get; set; }
}

public class WorkoutPlanDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FocusArea { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public bool Completed { get; set; }
}

public class WeightTrackingDto
{
    public double CurrentWeightKg { get; set; }
    public double TargetWeightKg { get; set; }
    public List<WeightHistoryPointDto> History { get; set; } = new();
}

public class WeightHistoryPointDto
{
    public string Date { get; set; } = string.Empty;
    public double WeightKg { get; set; }
}

public class ExerciseHistoryItemDto
{
    public string Date { get; set; } = string.Empty;
    public string ExerciseName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int CaloriesBurned { get; set; }
}
