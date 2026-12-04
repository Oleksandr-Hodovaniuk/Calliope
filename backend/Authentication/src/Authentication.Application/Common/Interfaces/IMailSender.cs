using Authentication.Application.Common.Models;

namespace Authentication.Application.Common.Interfaces;

public interface IMailSender
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
}
