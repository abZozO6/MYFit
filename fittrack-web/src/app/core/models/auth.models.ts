export interface RegisterRequest {
  fullName: string;
  email: string;
  password: string;
  confirmPassword: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface UserResponse {
  id: string;
  fullName: string;
  email: string;
}

export interface AuthResponse {
  token: string;
  user: UserResponse;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  token: string;
  newPassword: string;
  confirmPassword: string;
}

export interface MessageResponse {
  message: string;
}

export interface DailyActivity {
  steps: number;
  caloriesBurned: number;
  activeMinutes: number;
  dailyGoalPercent: number;
}

export interface WorkoutPlan {
  id: number;
  title: string;
  focusArea: string;
  durationMinutes: number;
  completed: boolean;
}

export interface WeightHistoryPoint {
  date: string;
  weightKg: number;
}

export interface WeightTracking {
  currentWeightKg: number;
  targetWeightKg: number;
  history: WeightHistoryPoint[];
}

export interface ExerciseHistoryItem {
  date: string;
  exerciseName: string;
  durationMinutes: number;
  caloriesBurned: number;
}

export interface FitnessDashboardResponse {
  fullName: string;
  dailyActivity: DailyActivity;
  workoutPlans: WorkoutPlan[];
  weightTracking: WeightTracking;
  exerciseHistory: ExerciseHistoryItem[];
}
