
using ClaimStatusTracker.Domain.Entities;
using ClaimStatusTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClaimStatusTracker.Infrastructure.Persistence;

public static class ClaimDataSeeder
{
    public static async Task SeedAsync(ClaimDbContext dbContext)
    {
        if (await dbContext.Claims.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var claims = new List<Claim>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ClaimNumber = "CLM-1001",
                CustomerName = "Priya N.",
                CustomerEmail = "priya@example.com",
                CustomerPhone = "+919876543210",
                CurrentStatus = ClaimStatus.Lodged,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                Version = 1
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClaimNumber = "CLM-1002",
                CustomerName = "Marcus T.",
                CustomerEmail = "marcus@example.com",
                CustomerPhone = null,
                CurrentStatus = ClaimStatus.UnderAssessment,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                Version = 1
            },
            new()
            {
                Id = Guid.NewGuid(),
                ClaimNumber = "CLM-1003",
                CustomerName = "Elena R.",
                CustomerEmail = null,
                CustomerPhone = null,
                CurrentStatus = ClaimStatus.AwaitingDocuments,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
                Version = 1
            }
        };

        await dbContext.Claims.AddRangeAsync(claims);
        await dbContext.SaveChangesAsync();
    }
}
