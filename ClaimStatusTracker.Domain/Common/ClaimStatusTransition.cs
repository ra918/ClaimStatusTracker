
using ClaimStatusTracker.Domain.Enums;

namespace ClaimStatusTracker.Domain.Common;

public static class ClaimStatusTransition
{
    public static bool IsValid(
        ClaimStatus currentStatus,
        ClaimStatus nextStatus)
    {
        return currentStatus switch
        {
            ClaimStatus.Lodged =>
                nextStatus == ClaimStatus.UnderAssessment ||
                nextStatus == ClaimStatus.Rejected,

            ClaimStatus.UnderAssessment =>
                nextStatus == ClaimStatus.AwaitingDocuments ||
                nextStatus == ClaimStatus.Approved ||
                nextStatus == ClaimStatus.Rejected,

            ClaimStatus.AwaitingDocuments =>
                nextStatus == ClaimStatus.UnderAssessment,

            ClaimStatus.Approved =>
                nextStatus == ClaimStatus.RepairInProgress ||
                nextStatus == ClaimStatus.Settled,

            ClaimStatus.RepairInProgress =>
                nextStatus == ClaimStatus.Settled,

            ClaimStatus.Settled => false,

            ClaimStatus.Rejected => false,

            _ => false
        };
    }
}
