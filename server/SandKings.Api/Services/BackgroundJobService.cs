using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class BackgroundJobService(SandKingsDbContext db) : IBackgroundJobService
{
    public async Task<BackgroundJob> EnqueueAsync(
        BackgroundJobCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.JobType) || string.IsNullOrWhiteSpace(request.IdempotencyKey))
            throw new ArgumentException("JobType and IdempotencyKey are required.");

        var existing = await db.BackgroundJobs
            .FirstOrDefaultAsync(job => job.IdempotencyKey == request.IdempotencyKey, cancellationToken);
        if (existing is not null)
            return existing;

        var now = DateTimeOffset.UtcNow;
        var job = new BackgroundJob
        {
            Id = Guid.NewGuid(),
            JobType = request.JobType,
            IdempotencyKey = request.IdempotencyKey,
            PayloadJson = request.PayloadJson,
            Status = "pending",
            Attempts = 0,
            ScheduledAtUtc = request.ScheduledAtUtc,
            CreatedAtUtc = now
        };

        db.BackgroundJobs.Add(job);
        await db.SaveChangesAsync(cancellationToken);
        return job;
    }

    public async Task<BackgroundJob?> ClaimNextAsync(
        string leaseOwner,
        TimeSpan leaseDuration,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var job = await db.BackgroundJobs
            .Where(item => item.Status == "pending" ||
                           (item.Status == "processing" && item.LeaseUntilUtc != null && item.LeaseUntilUtc <= now))
            .Where(item => item.ScheduledAtUtc <= now)
            .OrderBy(item => item.ScheduledAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (job is null)
            return null;

        job.Status = "processing";
        job.Attempts += 1;
        job.LeaseOwner = leaseOwner;
        job.LeaseUntilUtc = now.Add(leaseDuration);
        await db.SaveChangesAsync(cancellationToken);
        return job;
    }

    public async Task CompleteAsync(
        Guid jobId,
        string leaseOwner,
        CancellationToken cancellationToken = default)
    {
        var job = await db.BackgroundJobs
            .FirstOrDefaultAsync(item => item.Id == jobId && item.LeaseOwner == leaseOwner,
                cancellationToken);
        if (job is null)
            return;

        job.Status = "complete";
        job.LeaseOwner = null;
        job.LeaseUntilUtc = null;
        job.CompletedAtUtc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ReleaseAsync(
        Guid jobId,
        string leaseOwner,
        bool retry,
        CancellationToken cancellationToken = default)
    {
        var job = await db.BackgroundJobs
            .FirstOrDefaultAsync(item => item.Id == jobId && item.LeaseOwner == leaseOwner,
                cancellationToken);
        if (job is null)
            return;

        job.Status = retry && job.Attempts < 5 ? "pending" : "failed";
        job.LeaseOwner = null;
        job.LeaseUntilUtc = null;
        await db.SaveChangesAsync(cancellationToken);
    }
}
