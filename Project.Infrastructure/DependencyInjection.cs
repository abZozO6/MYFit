using Microsoft.Extensions.DependencyInjection;
using Project.Application.Interfaces;
using Project.Infrastructure.Persistence.Repositories;
using Project.Infrastructure.Security;
using Project.Infrastructure.Services;

namespace Project.Infrastructure;

/// <summary>
/// Dependency injection registration extensions for the Infrastructure layer.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
        services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IEmailService, MailKitEmailService>();

        return services;
    }
}
