using Authentication.Application.Common.Models;

namespace Authentication.Application.Interfaces;

public interface IMailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}
