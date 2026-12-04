using Authentication.Application.Interfaces;
using Authentication.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

internal class OutboxEmailSender(IServiceScopeFactory _scopeFactory, ILogger<OutboxEmailSender> _logger) : BackgroundService
{
    private const int MaxRetries = 5;
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);


    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox processing failed");
            }

            await Task.Delay(Interval, ct);
        }
    }
    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();

        var _context = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var _emailService = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var messages = await _context.OutboxMessages
            .Where(m => m.ProcessedAt == null && m.RetryCount < MaxRetries)
            .OrderBy(m => m.CreatedAt)
            .Take(20)
            .ToListAsync(ct);

        foreach (var message in messages)
        {
            try
            {
                var email = JsonSerializer.Deserialize<EmailMessage>(message.Content)
                    ?? throw new JsonException("Invalid email message payload");

                await _emailService.SendAsync(email, ct);

                message.ProcessedAt = DateTimeOffset.UtcNow;
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send outbox message {Id}", message.Id);

                message.RetryCount++;
            }
        }
        await _context.SaveChangesAsync(ct);
    }
}
