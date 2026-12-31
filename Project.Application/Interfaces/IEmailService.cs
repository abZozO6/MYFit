namespace Project.Application.Interfaces;

/// <summary>
/// Sends transactional emails for authentication workflows.
/// </summary>
public interface IEmailService
{
    Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink);
}
