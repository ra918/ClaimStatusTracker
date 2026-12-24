
using ClaimStatusTracker.Application.Services;
using ClaimStatusTracker.Domain.Entities;
using ClaimStatusTracker.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ClaimStatusTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly ClaimStatusChangeService _claimStatusChangeService;

    public ClaimsController(
        ClaimStatusChangeService claimStatusChangeService)
    {
        _claimStatusChangeService = claimStatusChangeService;
    }

    [HttpPatch("{claimNumber}/status")]
    public IActionResult ChangeStatus(
        string claimNumber,
        [FromBody] ChangeClaimStatusRequest request)
    {
        return StatusCode(
            StatusCodes.Status501NotImplemented,
            "Claim status API implementation is pending.");
    }
}

public class ChangeClaimStatusRequest
{
    public ClaimStatus NewStatus { get; set; }

    public string? RejectionReason { get; set; }

    public int ExpectedVersion { get; set; }
}
