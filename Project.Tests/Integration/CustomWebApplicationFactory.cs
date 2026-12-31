using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using Project.Application.Interfaces;
using Project.Infrastructure.Persistence;

namespace Project.Tests.Integration;

/// <summary>
/// Custom WebApplicationFactory replacing PostgreSQL with EF Core InMemory and mocking email delivery.
/// </summary>
public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    private readonly string _databaseName = $"FitTrackIntegrationDb_{Guid.NewGuid()}";

    public Mock<IEmailService> EmailServiceMock { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "integration-test-jwt-signing-key-at-least-32-chars",
                ["Jwt:Issuer"] = "FitTrack.API",
                ["Jwt:Audience"] = "FitTrack.Client",
                ["Jwt:ExpiryMinutes"] = "60",
                ["FrontendUrl"] = "http://localhost:4200"
            });
        });

        builder.ConfigureServices(services =>
        {
            var dbDescriptors = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType == typeof(AppDbContext) ||
                    (d.ServiceType.IsGenericType &&
                     d.ServiceType.GetGenericTypeDefinition().Name.StartsWith("IDbContextOptionsConfiguration")))
                .ToList();

            foreach (var descriptor in dbDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            services.RemoveAll<IEmailService>();
            services.AddSingleton(EmailServiceMock.Object);
        });
    }
}
