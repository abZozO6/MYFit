using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Project.Application.DTOs.Auth;
using Project.Application.DTOs.Fitness;

namespace Project.Tests.Integration;

public class AuthAndFitnessIntegrationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [Fact]
    public async Task GetFitnessDashboard_WithoutToken_ReturnsUnauthorized()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/fitness/dashboard");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_NewUserReturnsCreated_AndDuplicateEmailReturnsConflict()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var registerPayload = new RegisterRequestDto
        {
            FullName = "Alex Mercer",
            Email = "alex.mercer@example.com",
            Password = "StrongPassword!123",
            ConfirmPassword = "StrongPassword!123"
        };

        var firstResponse = await client.PostAsJsonAsync("/api/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var createdAuth = await firstResponse.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
        Assert.NotNull(createdAuth);
        Assert.False(string.IsNullOrWhiteSpace(createdAuth.Token));
        Assert.Equal("Alex Mercer", createdAuth.User.FullName);
        Assert.Equal("alex.mercer@example.com", createdAuth.User.Email);

        var duplicateResponse = await client.PostAsJsonAsync("/api/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorizedWithExactMessage()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var registerPayload = new RegisterRequestDto
        {
            FullName = "Jordan Lee",
            Email = "jordan.lee@example.com",
            Password = "CorrectPassword!123",
            ConfirmPassword = "CorrectPassword!123"
        };
        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", registerPayload);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "jordan.lee@example.com",
            Password = "WrongPassword!999"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);

        var errorPayload = await loginResponse.Content.ReadFromJsonAsync<ErrorResponse>(JsonOptions);
        Assert.NotNull(errorPayload);
        Assert.Equal("Invalid email or password", errorPayload.Message);
    }

    [Fact]
    public async Task Login_ValidCredentials_AllowsAccessToMeAndFitnessDashboard()
    {
        await using var factory = new CustomWebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
        {
            FullName = "Taylor Brooks",
            Email = "taylor.brooks@example.com",
            Password = "StrongPassword!123",
            ConfirmPassword = "StrongPassword!123"
        });
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = "taylor.brooks@example.com",
            Password = "StrongPassword!123"
        });
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var authResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponseDto>(JsonOptions);
        Assert.NotNull(authResult);
        Assert.False(string.IsNullOrWhiteSpace(authResult.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", authResult.Token);

        var meResponse = await client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);

        var meUser = await meResponse.Content.ReadFromJsonAsync<UserResponseDto>(JsonOptions);
        Assert.NotNull(meUser);
        Assert.Equal("Taylor Brooks", meUser.FullName);
        Assert.Equal("taylor.brooks@example.com", meUser.Email);

        var dashboardResponse = await client.GetAsync("/api/fitness/dashboard");
        Assert.Equal(HttpStatusCode.OK, dashboardResponse.StatusCode);

        var dashboard = await dashboardResponse.Content.ReadFromJsonAsync<FitnessDashboardResponseDto>(JsonOptions);
        Assert.NotNull(dashboard);
        Assert.Equal("Taylor Brooks", dashboard.FullName);
        Assert.NotNull(dashboard.DailyActivity);
        Assert.True(dashboard.DailyActivity.Steps > 0);
        Assert.NotEmpty(dashboard.WorkoutPlans);
        Assert.NotNull(dashboard.WeightTracking);
        Assert.NotEmpty(dashboard.WeightTracking.History);
        Assert.NotEmpty(dashboard.ExerciseHistory);
    }

    private sealed class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }
}
