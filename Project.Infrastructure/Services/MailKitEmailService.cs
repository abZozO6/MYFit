using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Project.Application.Interfaces;

namespace Project.Infrastructure.Services;

/// <summary>
/// MailKit SMTP implementation of <see cref="IEmailService"/>.
/// </summary>
public class MailKitEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public MailKitEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string fullName, string resetLink)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(resetLink);

        var host = _configuration["Smtp:Host"]
            ?? throw new InvalidOperationException("Configuration value 'Smtp:Host' is missing.");
        var portValue = _configuration["Smtp:Port"];
        var port = int.TryParse(portValue, out var parsedPort) ? parsedPort : 587;
        var username = _configuration["Smtp:Username"];
        var password = _configuration["Smtp:Password"];
        var fromEmail = _configuration["Smtp:FromEmail"]
            ?? throw new InvalidOperationException("Configuration value 'Smtp:FromEmail' is missing.");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(fromEmail));
        message.To.Add(new MailboxAddress(fullName, toEmail));
        message.Subject = "Reset Your Password";

        var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(fullName) ? "there" : fullName);
        var safeLink = WebUtility.HtmlEncode(resetLink);

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"Hello {fullName},\n\nUse the link below to reset your password:\n{resetLink}\n",
            HtmlBody = $"""
                <p>Hello {safeName},</p>
                <p>Use the link below to reset your password:</p>
                <p><a href="{safeLink}">Reset Password</a></p>
                """
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(host, port, SecureSocketOptions.StartTlsWhenAvailable);

        if (!string.IsNullOrWhiteSpace(username))
        {
            await client.AuthenticateAsync(username, password ?? string.Empty);
        }

        await client.SendAsync(new SendRequest(message));
        await client.DisconnectAsync(true);
    }
}
