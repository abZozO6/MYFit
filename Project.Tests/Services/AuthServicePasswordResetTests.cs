using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Project.Application.DTOs.Auth;
using Project.Application.Exceptions;
using Project.Application.Interfaces;
using Project.Application.Options;
using Project.Application.Services;
using Project.Domain.Entities;
using Project.Infrastructure.Persistence;
using Project.Infrastructure.Persistence.Repositories;
using Project.Infrastructure.Security;

namespace Project.Tests.Services;

public class AuthServicePasswordResetTests
{
    private const string GenericMessage =
        "If an account with that email exists, a password reset link has been sent.";

    private static (
        AuthService Service,
        AppDbContext DbContext,
        BcryptPasswordHasher PasswordHasher,
        JwtTokenService TokenService,
        Mock<IEmailService> EmailServiceMock) CreateTestHarness()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new AppDbContext(options);
        var userRepository = new UserRepository(dbContext);
        var tokenRepository = new PasswordResetTokenRepository(dbContext);
        var passwordHasher = new BcryptPasswordHasher();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "phase4-test-secret-signing-key-at-least-32-chars",
                ["Jwt:Issuer"] = "Project.API",
                ["Jwt:Audience"] = "Project.Client",
                ["Jwt:ExpiryMinutes"] = "60"
            })
            .Build();

        var tokenService = new JwtTokenService(configuration);
        var emailServiceMock = new Mock<IEmailService>();
        var authSettings = new AuthSettings { FrontendUrl = "https://app.example.com" };

        var service = new AuthService(
            userRepository,
            tokenRepository,
            passwordHasher,
            tokenService,
            emailServiceMock.Object,
            authSettings);

        return (service, dbContext, passwordHasher, tokenService, emailServiceMock);
    }

    [Fact]
    public async Task ForgotPasswordAsync_ExistingEmail_SavesHashedTokenWith15MinExpiryAndSendsEmailOnce()
    {
        var (service, dbContext, passwordHasher, tokenService, emailServiceMock) = CreateTestHarness();
        await using var _ = dbContext;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = passwordHasher.Hash("OriginalPass!123")
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        string? capturedLink = null;
        emailServiceMock
            .Setup(e => e.SendPasswordResetEmailAsync(user.Email, user.FullName, It.IsAny<string>()))
            .Callback<string, string, string>((_, _, link) => capturedLink = link)
            .Returns(Task.CompletedTask);

        var before = DateTime.UtcNow;
        var message = await service.ForgotPasswordAsync(new ForgotPasswordRequestDto
        {
            Email = "  JANE.DOE@example.com "
        });
        var after = DateTime.UtcNow;

        Assert.Equal(GenericMessage, message);
        emailServiceMock.Verify(
            e => e.SendPasswordResetEmailAsync(user.Email, user.FullName, It.IsAny<string>()),
            Times.Once);

        Assert.NotNull(capturedLink);
        Assert.StartsWith("https://app.example.com/reset-password?token=", capturedLink);

        var rawToken = Uri.UnescapeDataString(capturedLink.Split("token=")[1]);
        var expectedHash = tokenService.ComputeSha256Hash(rawToken);

        var storedToken = await dbContext.PasswordResetTokens.SingleOrDefaultAsync();
        Assert.NotNull(storedToken);
        Assert.Equal(user.Id, storedToken.UserId);
        Assert.Equal(expectedHash, storedToken.TokenHash);
        Assert.NotEqual(rawToken, storedToken.TokenHash);
        Assert.Null(storedToken.UsedAt);
        Assert.InRange(storedToken.ExpiresAt, before.AddMinutes(14.9), after.AddMinutes(15.1));
    }

    [Fact]
    public async Task ForgotPasswordAsync_NonExistentEmail_ReturnsGenericMessageWithoutSendingEmail()
    {
        var (service, dbContext, _, _, emailServiceMock) = CreateTestHarness();
        await using var _ = dbContext;

        var message = await service.ForgotPasswordAsync(new ForgotPasswordRequestDto
        {
            Email = "nobody@example.com"
        });

        Assert.Equal(GenericMessage, message);
        Assert.Empty(await dbContext.PasswordResetTokens.ToListAsync());
        emailServiceMock.Verify(
            e => e.SendPasswordResetEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidToken_UpdatesPasswordSetsUsedAtAndAllowsLoginWithNewPassword()
    {
        var (service, dbContext, passwordHasher, _, emailServiceMock) = CreateTestHarness();
        await using var _ = dbContext;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = passwordHasher.Hash("OldPassword!123")
        };
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        string? capturedLink = null;
        emailServiceMock
            .Setup(e => e.SendPasswordResetEmailAsync(user.Email, user.FullName, It.IsAny<string>()))
            .Callback<string, string, string>((_, _, link) => capturedLink = link)
            .Returns(Task.CompletedTask);

        await service.ForgotPasswordAsync(new ForgotPasswordRequestDto { Email = user.Email });
        var rawToken = Uri.UnescapeDataString(capturedLink!.Split("token=")[1]);

        await service.ResetPasswordAsync(new ResetPasswordRequestDto
        {
            Token = rawToken,
            NewPassword = "NewPassword!456",
            ConfirmPassword = "NewPassword!456"
        });

        var updatedToken = await dbContext.PasswordResetTokens.SingleAsync();
        Assert.NotNull(updatedToken.UsedAt);

        var loginResult = await service.LoginAsync(new LoginRequestDto
        {
            Email = user.Email,
            Password = "NewPassword!456"
        });

        Assert.False(string.IsNullOrWhiteSpace(loginResult.Token));
        Assert.Equal(user.Id, loginResult.User.Id);

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new LoginRequestDto
        {
            Email = user.Email,
            Password = "OldPassword!123"
        }));
    }

    [Fact]
    public async Task ResetPasswordAsync_AlreadyUsedToken_ThrowsBadRequestException()
    {
        var (service, dbContext, passwordHasher, tokenService, _) = CreateTestHarness();
        await using var _ = dbContext;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = passwordHasher.Hash("OldPassword!123")
        };

        const string rawToken = "used-raw-token";
        dbContext.Users.Add(user);
        dbContext.PasswordResetTokens.Add(new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenService.ComputeSha256Hash(rawToken),
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            UsedAt = DateTime.UtcNow.AddMinutes(-1)
        });
        await dbContext.SaveChangesAsync();

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            service.ResetPasswordAsync(new ResetPasswordRequestDto
            {
                Token = rawToken,
                NewPassword = "NewPassword!456",
                ConfirmPassword = "NewPassword!456"
            }));

        Assert.Equal("Reset link is invalid or has expired.", exception.Message);
    }

    [Fact]
    public async Task ResetPasswordAsync_ExpiredToken_ThrowsBadRequestException()
    {
        var (service, dbContext, passwordHasher, tokenService, _) = CreateTestHarness();
        await using var _ = dbContext;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Jane Doe",
            Email = "jane.doe@example.com",
            PasswordHash = passwordHasher.Hash("OldPassword!123")
        };

        const string rawToken = "expired-raw-token";
        dbContext.Users.Add(user);
        dbContext.PasswordResetTokens.Add(new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = tokenService.ComputeSha256Hash(rawToken),
            ExpiresAt = DateTime.UtcNow.AddMinutes(-5),
            UsedAt = null
        });
        await dbContext.SaveChangesAsync();

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            service.ResetPasswordAsync(new ResetPasswordRequestDto
            {
                Token = rawToken,
                NewPassword = "NewPassword!456",
                ConfirmPassword = "NewPassword!456"
            }));

        Assert.Equal("Reset link is invalid or has expired.", exception.Message);
    }

    [Fact]
    public async Task ResetPasswordAsync_InvalidRandomToken_ThrowsBadRequestException()
    {
        var (service, dbContext, _, _, _) = CreateTestHarness();
        await using var _ = dbContext;

        var exception = await Assert.ThrowsAsync<BadRequestException>(() =>
            service.ResetPasswordAsync(new ResetPasswordRequestDto
            {
                Token = "completely-random-invalid-token",
                NewPassword = "NewPassword!456",
                ConfirmPassword = "NewPassword!456"
            }));

        Assert.Equal("Reset link is invalid or has expired.", exception.Message);
    }
}
