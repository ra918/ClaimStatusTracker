
using ClaimStatusTracker.Application.Services;
using ClaimStatusTracker.Domain.Entities;
using ClaimStatusTracker.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using ClaimStatusTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClaimStatusTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly ClaimStatusChangeService _claimStatusChangeService;
    private readonly ClaimDbContext _dbContext;

    public ClaimsController(
        ClaimStatusChangeService claimStatusChangeService,
        ClaimDbContext dbContext)
    {
        _claimStatusChangeService = claimStatusChangeService;
        _dbContext = dbContext;
    }

    [HttpPatch("{claimNumber}/status")]
    public async Task<IActionResult> ChangeStatus(
        string claimNumber,
        [FromBody] ChangeClaimStatusRequest request,
        [FromHeader(Name = "X-Adjuster-Id")] string? adjusterId)
    {
        // 1. Validate adjuster identity
        if (string.IsNullOrWhiteSpace(adjusterId) ||
            adjusterId.Trim().Length > 100)
        {
            return BadRequest(new
            {
                message = "A valid X-Adjuster-Id header is required."
            });
        }

        adjusterId = adjusterId.Trim();

        // 2. Validate expected version
        if (request.ExpectedVersion <= 0)
        {
            return BadRequest(new
            {
                message = "ExpectedVersion must be greater than zero."
            });
        }

        // 3. Find claim
        var claim = await _dbContext.Claims
            .SingleOrDefaultAsync(x => x.ClaimNumber == claimNumber);

        if (claim is null)
        {
            return NotFound(new
            {
                message = $"Claim {claimNumber} was not found."
            });
        }

        // 4. Check for an outdated version
        if (claim.Version != request.ExpectedVersion)
        {
            return Conflict(new
            {
                message = "This claim was updated by another adjuster. Refresh and try again.",
                expectedVersion = request.ExpectedVersion,
                currentVersion = claim.Version
            });
        }

        // 5. Validate transition and create audit history
        var result = _claimStatusChangeService.ChangeStatus(
            claim,
            request.NewStatus,
            request.RejectionReason,
            adjusterId);

        if (!result.IsSuccess)
        {
            return BadRequest(new
            {
                message = result.Message
            });
        }

        // 6. Increment version
        claim.Version++;

        // 7. Save claim and audit history atomically
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        try
        {
            _dbContext.ClaimStatusHistories.Add(result.History!);

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new
            {
                message = "This claim was updated by another adjuster. Refresh and try again."
            });
        }

        // 8. Return successful response
        return Ok(new
        {
            message = result.Message,
            claimNumber = claim.ClaimNumber,
            currentStatus = claim.CurrentStatus.ToString(),
            version = claim.Version,
            historyId = result.History!.Id
        });
    }
}

public class ChangeClaimStatusRequest
{
    public ClaimStatus NewStatus { get; set; }

    public string? RejectionReason { get; set; }

    public int ExpectedVersion { get; set; }
}
