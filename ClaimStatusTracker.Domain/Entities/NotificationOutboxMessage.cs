
namespace ClaimStatusTracker.Domain.Entities;

public class NotificationOutboxMessage
{
    public Guid Id { get; set; }

    public Guid ClaimId { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string? RecipientEmail { get; set; }

    public string Template { get; set; } = string.Empty;

    public string PayloadJson { get; set; } = string.Empty;

    public string IdempotencyKey { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";

    public int AttemptCount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime NextAttemptAtUtc { get; set; }

    public DateTime? SentAtUtc { get; set; }

    public string? VendorMessageId { get; set; }

    public string? LastError { get; set; }
}
