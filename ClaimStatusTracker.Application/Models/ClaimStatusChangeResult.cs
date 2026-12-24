using ClaimStatusTracker.Domain.Entities;

namespace ClaimStatusTracker.Application.Models;

public class ClaimStatusChangeResult
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; } = string.Empty;
    public ClaimStatusHistory? History { get; set; }
}