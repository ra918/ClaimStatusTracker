using ClaimStatusTracker.Domain.Enums;

namespace ClaimStatusTracker.Domain.Entities;

public class ClaimStatusHistory
{
    public Guid Id { get; set; }

    public Guid ClaimId { get; set; }

    public ClaimStatus PreviousStatus { get; set; }

    public ClaimStatus NewStatus { get; set; }

    public string ChangedBy { get; set; } = string.Empty;

    public DateTime ChangedAtUtc { get; set; }

    public string? RejectionReason { get; set; }
}