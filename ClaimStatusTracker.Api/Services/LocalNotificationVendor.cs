
using System.Collections.Concurrent;

namespace ClaimStatusTracker.Api.Services;

public interface ILocalNotificationVendor
{
    Task<NotificationVendorResult> SendAsync(
        string recipient,
        string template,
        string payloadJson,
        string idempotencyKey,
        CancellationToken cancellationToken);
}

public sealed record NotificationVendorResult(
    int StatusCode,
    string? MessageId = null,
    bool IsDuplicate = false,
    int? RetryAfterSeconds = null,
    string? Error = null)
{
    public bool IsAccepted => StatusCode == 202;
}

public class LocalNotificationVendor : ILocalNotificationVendor
{
    private sealed record CachedMessage(
        string MessageId,
        DateTime CreatedAtUtc);

    private readonly ConcurrentDictionary<string, CachedMessage>
        _messages = new();

    private readonly Queue<DateTime> _requests = new();

    private readonly object _rateLimitLock = new();

    private const int MaxRequestsPerSecond = 5;

    public async Task<NotificationVendorResult> SendAsync(
        string recipient,
        string template,
        string payloadJson,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(recipient) ||
            string.IsNullOrWhiteSpace(template) ||
            string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return new NotificationVendorResult(
                400,
                Error: "Recipient, template and idempotency key are required.");
        }

        // Return the original message for duplicate requests within 24 hours.
        if (_messages.TryGetValue(idempotencyKey, out var existing))
        {
            if (DateTime.UtcNow - existing.CreatedAtUtc < TimeSpan.FromHours(24))
            {
                return new NotificationVendorResult(
                    202,
                    existing.MessageId,
                    IsDuplicate: true);
            }

            _messages.TryRemove(idempotencyKey, out _);
        }

        // Enforce the limit of five requests per second.
        lock (_rateLimitLock)
        {
            var now = DateTime.UtcNow;

            while (_requests.Count > 0 &&
                   now - _requests.Peek() >= TimeSpan.FromSeconds(1))
            {
                _requests.Dequeue();
            }

            if (_requests.Count >= MaxRequestsPerSecond)
            {
                var retryAfter = Math.Max(
                    1,
                    (int)Math.Ceiling(
                        1 - (now - _requests.Peek()).TotalSeconds));

                return new NotificationVendorResult(
                    429,
                    RetryAfterSeconds: retryAfter,
                    Error: "Vendor rate limit exceeded.");
            }

            _requests.Enqueue(now);
        }

        // Simulate provider latency between 200 ms and 3 seconds.
        var delayMs = Random.Shared.Next(200, 3001);

        await Task.Delay(delayMs, cancellationToken);

        // Simulate approximately one failure in five requests.
        if (Random.Shared.Next(5) == 0)
        {
            return new NotificationVendorResult(
                503,
                Error: "Simulated notification vendor outage.");
        }

        var messageId = Guid.NewGuid().ToString("N");

        var cachedMessage = new CachedMessage(
            messageId,
            DateTime.UtcNow);

        // Thread-safe duplicate protection.
        var storedMessage = _messages.GetOrAdd(
            idempotencyKey,
            cachedMessage);

        return new NotificationVendorResult(
            202,
            storedMessage.MessageId,
            IsDuplicate: storedMessage.MessageId != messageId);
    }
}
