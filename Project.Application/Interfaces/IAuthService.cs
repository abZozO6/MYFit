using Project.Application.DTOs.Auth;

namespace Project.Application.Interfaces;

/// <summary>
/// Application service for user registration, login, and profile retrieval.
/// </summary>
public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<UserResponseDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
