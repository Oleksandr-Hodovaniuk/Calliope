using Authentication.Application.Common.Interfaces;
using Authentication.Application.Common.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Authentication.Infrastructure.Email;

internal class SmtpMailSender(IOptions<SmtpOptions> options) : IMailSender
{
    private readonly SmtpOptions _settings = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
        mime.To.Add(MailboxAddress.Parse(message.To));
        mime.Subject = message.Subject;
        mime.Body = new TextPart(message.IsHtml ? "html" : "plain") { Text = message.Body };

        using var client = new SmtpClient();

        await client.ConnectAsync(
            _settings.Host,
            _settings.Port,
            _settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.None,
            ct);

        var hasUsername = !string.IsNullOrWhiteSpace(_settings.Username);
        var hasPassword = !string.IsNullOrWhiteSpace(_settings.Password);

        if (hasUsername != hasPassword)
        {
            throw new InvalidOperationException(
                "SMTP Username and Password must be provided together."
            );
        }

        if (hasUsername)
        {
            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password,
                ct
            );
        }

        await client.SendAsync(FormatOptions.Default, mime, ct);
        await client.DisconnectAsync(true, ct);
    }
}
