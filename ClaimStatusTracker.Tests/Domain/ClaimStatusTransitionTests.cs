
using ClaimStatusTracker.Domain.Common;
using ClaimStatusTracker.Domain.Enums;

namespace ClaimStatusTracker.Tests.Domain;

public class ClaimStatusTransitionTests
{
    [Theory]
    [InlineData(ClaimStatus.Lodged, ClaimStatus.UnderAssessment, true)]
    [InlineData(ClaimStatus.Lodged, ClaimStatus.Rejected, true)]
    [InlineData(ClaimStatus.Lodged, ClaimStatus.Approved, false)]
    [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.Approved, true)]
    [InlineData(ClaimStatus.UnderAssessment, ClaimStatus.AwaitingDocuments, true)]
    [InlineData(ClaimStatus.AwaitingDocuments, ClaimStatus.UnderAssessment, true)]
    [InlineData(ClaimStatus.Approved, ClaimStatus.RepairInProgress, true)]
    [InlineData(ClaimStatus.Approved, ClaimStatus.Settled, true)]
    [InlineData(ClaimStatus.RepairInProgress, ClaimStatus.Settled, true)]
    [InlineData(ClaimStatus.Settled, ClaimStatus.Approved, false)]
    [InlineData(ClaimStatus.Rejected, ClaimStatus.Lodged, false)]
    public void IsValid_ShouldReturnExpectedResult(
        ClaimStatus currentStatus,
        ClaimStatus nextStatus,
        bool expected)
    {
        // Act
        var result = ClaimStatusTransition.IsValid(
            currentStatus,
            nextStatus);

        // Assert
        Assert.Equal(expected, result);
    }
}
