using ClaimStatusTracker.Domain.Enums;

namespace ClaimStatusTracker.Domain.Entities;

public class Claim
{
    public Guid Id { get; set; }

    public string ClaimNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string? CustomerEmail { get; set; }

    public string? CustomerPhone { get; set; }

    public ClaimStatus CurrentStatus { get; set; }

    public string? RejectionReason { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
    public int Version { get; set; } = 1;
}
