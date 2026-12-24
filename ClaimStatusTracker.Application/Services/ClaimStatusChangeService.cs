
using ClaimStatusTracker.Application.Models;
using ClaimStatusTracker.Domain.Common;
using ClaimStatusTracker.Domain.Entities;
using ClaimStatusTracker.Domain.Enums;

namespace ClaimStatusTracker.Application.Services;

public class ClaimStatusChangeService
{
    public ClaimStatusChangeResult ChangeStatus(
        Claim claim,
        ClaimStatus nextStatus,
        string? rejectionReason,
        string changedBy)
    {
        // 1. Validate the status transition
        if (!ClaimStatusTransition.IsValid(
                claim.CurrentStatus,
                nextStatus))
        {
            return new ClaimStatusChangeResult
            {
                IsSuccess = false,
                Message = "Invalid claim status transition."
            };
        }

        // 2. Validate rejection reason
        if (nextStatus == ClaimStatus.Rejected &&
            string.IsNullOrWhiteSpace(rejectionReason))
        {
            return new ClaimStatusChangeResult
            {
                IsSuccess = false,
                Message = "Rejection reason is mandatory."
            };
        }

        // 3. Capture previous status before updating
        var previousStatus = claim.CurrentStatus;

        // 4. Update claim
        claim.CurrentStatus = nextStatus;

        claim.RejectionReason =
            nextStatus == ClaimStatus.Rejected
                ? rejectionReason!.Trim()
                : null;

        claim.UpdatedAtUtc = DateTime.UtcNow;

        // 5. Create audit history
        var history = new ClaimStatusHistory
        {
            Id = Guid.NewGuid(),
            ClaimId = claim.Id,
            PreviousStatus = previousStatus,
            NewStatus = nextStatus,
            ChangedBy = changedBy,
            ChangedAtUtc = DateTime.UtcNow,
            RejectionReason = claim.RejectionReason
        };

        // 6. Return result with audit history
        return new ClaimStatusChangeResult
        {
            IsSuccess = true,
            Message = "Claim status updated successfully.",
            History = history
        };
    }
}
