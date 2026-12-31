using System.ComponentModel.DataAnnotations;

namespace Project.Application.DTOs.Auth;

/// <summary>
/// Request payload to complete a password reset using a one-time token.
/// </summary>
public class ResetPasswordRequestDto
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(NewPassword))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
