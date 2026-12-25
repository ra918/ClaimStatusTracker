
using ClaimStatusTracker.Api.Services;
using ClaimStatusTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClaimStatusTracker.Api.Services;

public class NotificationOutboxWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILocalNotificationVendor _vendor;
    private readonly ILogger<NotificationOutboxWorker> _logger;

    private const int BatchSize = 10;
    private const int MaxAttempts = 5;

    public NotificationOutboxWorker(
        IServiceScopeFactory scopeFactory,
        ILocalNotificationVendor vendor,
        ILogger<NotificationOutboxWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _vendor = vendor;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Notification outbox worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingNotificationsAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while processing notification outbox.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Notification outbox worker stopped.");
    }

    private async Task ProcessPendingNotificationsAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ClaimDbContext>();

        var pendingMessages = await dbContext.NotificationOutboxMessages
            .Where(x =>
                x.Status == "Pending" &&
                x.NextAttemptAtUtc <= DateTime.UtcNow)
            .OrderBy(x => x.CreatedAtUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in pendingMessages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var result = await _vendor.SendAsync(
                    message.RecipientEmail!,
                    message.Template,
                    message.PayloadJson,
                    message.IdempotencyKey,
                    cancellationToken);

                message.AttemptCount++;

                if (result.IsAccepted)
                {
                    message.Status = "Sent";
                    message.VendorMessageId = result.MessageId;
                    message.SentAtUtc = DateTime.UtcNow;
                    message.LastError = null;

                    _logger.LogInformation(
                        "Notification sent for claim {ClaimNumber}. MessageId: {MessageId}",
                        message.ClaimNumber,
                        result.MessageId);
                }
                else
                {
                    RecordFailure(
                        message,
                        result.Error ?? "Notification vendor rejected the request.",
                        result.StatusCode == 429 ||
                        result.StatusCode >= 500);
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                message.AttemptCount++;

                RecordFailure(
                    message,
                    ex.Message,
                    isTransient: true);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private void RecordFailure(
        Domain.Entities.NotificationOutboxMessage message,
        string error,
        bool isTransient)
    {
        message.LastError = error;

        if (!isTransient || message.AttemptCount >= MaxAttempts)
        {
            message.Status = "Failed";

            _logger.LogWarning(
                "Notification failed permanently for claim {ClaimNumber}. Error: {Error}",
                message.ClaimNumber,
                error);

            return;
        }

        // Exponential backoff: 2, 4, 8 and 16 seconds.
        var delaySeconds = Math.Min(
            Math.Pow(2, message.AttemptCount),
            60);

        message.Status = "Pending";
        message.NextAttemptAtUtc =
            DateTime.UtcNow.AddSeconds(delaySeconds);

        _logger.LogWarning(
            "Notification retry scheduled for claim {ClaimNumber}. Attempt: {Attempt}. Retry in {Delay} seconds.",
            message.ClaimNumber,
            message.AttemptCount,
            delaySeconds);
    }
}
