using Project.Application.DTOs.Auth;
using Project.Application.Exceptions;
using Project.Application.Interfaces;
using Project.Application.Options;
using Project.Domain.Entities;

namespace Project.Application.Services;

/// <summary>
/// Implements core authentication workflows: registration, login, password reset, and current user lookup.
/// </summary>
public class AuthService : IAuthService
{
    private const string InvalidCredentialsMessage = "Invalid email or password";
    private const string GenericForgotPasswordMessage =
        "If an account with that email exists, a password reset link has been sent.";
    private const string InvalidOrExpiredResetTokenMessage = "Reset link is invalid or has expired.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly AuthSettings _authSettings;

    public AuthService(
        IUserRepository userRepository,
        IPasswordResetTokenRepository passwordResetTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IEmailService emailService,
        AuthSettings? authSettings = null)
    {
        _userRepository = userRepository;
        _passwordResetTokenRepository = passwordResetTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _emailService = emailService;
        _authSettings = authSettings ?? new AuthSettings();
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var normalizedEmail = NormalizeEmail(request.Email);

        if (await _userRepository.ExistsByEmailAsync(normalizedEmail, cancellationToken))
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        return BuildAuthResponse(user);
    }

    public async Task<UserResponseDto> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("User not found or unauthorized.");
        }

        return MapUserResponse(user);
    }

    public async Task<string> ForgotPasswordAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is not null)
        {
            var rawToken = _tokenService.GenerateSecureRandomToken();
            var tokenHash = _tokenService.ComputeSha256Hash(rawToken);

            var resetToken = new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15),
                UsedAt = null
            };

            await _passwordResetTokenRepository.AddAsync(resetToken, cancellationToken);
            await _passwordResetTokenRepository.SaveChangesAsync(cancellationToken);

            var baseUrl = (_authSettings.FrontendUrl ?? string.Empty).TrimEnd('/');
            var resetLink = $"{baseUrl}/reset-password?token={Uri.EscapeDataString(rawToken)}";

            await _emailService.SendPasswordResetEmailAsync(user.Email, user.FullName, resetLink);
        }

        return GenericForgotPasswordMessage;
    }

    public async Task ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tokenHash = _tokenService.ComputeSha256Hash(request.Token);
        var tokenRecord = await _passwordResetTokenRepository.GetByTokenHashWithUserAsync(tokenHash, cancellationToken);

        if (tokenRecord is null || tokenRecord.UsedAt is not null || tokenRecord.ExpiresAt <= DateTime.UtcNow)
        {
            throw new BadRequestException(InvalidOrExpiredResetTokenMessage);
        }

        tokenRecord.User.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        tokenRecord.UsedAt = DateTime.UtcNow;

        await _passwordResetTokenRepository.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();

    private AuthResponseDto BuildAuthResponse(User user) =>
        new()
        {
            Token = _tokenService.GenerateJwtToken(user),
            User = MapUserResponse(user)
        };

    private static UserResponseDto MapUserResponse(User user) =>
        new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };
}
