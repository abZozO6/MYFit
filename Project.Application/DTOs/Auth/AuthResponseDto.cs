namespace Project.Application.DTOs.Auth;

/// <summary>
/// Response payload containing a JWT access token and user details.
/// </summary>
public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}
