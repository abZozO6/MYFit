using System.ComponentModel.DataAnnotations;

namespace Project.Application.DTOs.Auth;

/// <summary>
/// Request payload to initiate a password reset email.
/// </summary>
public class ForgotPasswordRequestDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
