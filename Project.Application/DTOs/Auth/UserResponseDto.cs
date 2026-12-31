namespace Project.Application.DTOs.Auth;

/// <summary>
/// Public user representation returned by authentication endpoints.
/// </summary>
public class UserResponseDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
