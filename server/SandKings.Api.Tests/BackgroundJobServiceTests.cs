using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class BackgroundJobServiceTests
{
    private static async Task<(SandKingsDbContext Db, BackgroundJobService Service)> CreateFixtureAsync()
    {
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var db = new SandKingsDbContext(options);
        var service = new BackgroundJobService(db);
        await Task.CompletedTask;
        return (db, service);
    }

    [Fact]
    public async Task EnqueueIsIdempotent()
    {
        var (db, service) = await CreateFixtureAsync();
        var request = new BackgroundJobCreateRequest("building.complete", "building.1.complete", "{}", DateTimeOffset.UtcNow);

        var first = await service.EnqueueAsync(request);
        var repeated = await service.EnqueueAsync(request);

        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.BackgroundJobs.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task ClaimAndCompleteAreSerialized()
    {
        var (db, service) = await CreateFixtureAsync();
        var job = await service.EnqueueAsync(new BackgroundJobCreateRequest(
            "army.complete", "army.queue.1.complete", "{}", DateTimeOffset.UtcNow.AddSeconds(-1)));

        var claimed = await service.ClaimNextAsync("test-worker", TimeSpan.FromMinutes(1));

        Assert.NotNull(claimed);
        Assert.Equal(job.Id, claimed.Id);
        Assert.Equal("processing", claimed.Status);

        await service.CompleteAsync(job.Id, "test-worker");

        var completed = await db.BackgroundJobs.FindAsync(job.Id);
        Assert.Equal("complete", completed!.Status);
        Assert.NotNull(completed.CompletedAtUtc);
        await db.DisposeAsync();
    }

    [Fact]
    public async Task FailedJobCanBeReleasedForRetry()
    {
        var (db, service) = await CreateFixtureAsync();
        var job = await service.EnqueueAsync(new BackgroundJobCreateRequest(
            "building.complete", "building.2.complete", "{}", DateTimeOffset.UtcNow.AddSeconds(-1)));

        await service.ClaimNextAsync("test-worker", TimeSpan.FromMinutes(1));
        await service.ReleaseAsync(job.Id, "test-worker", true);

        var retried = await db.BackgroundJobs.FindAsync(job.Id);
        Assert.Equal("pending", retried!.Status);
        Assert.Null(retried.LeaseOwner);
        await db.DisposeAsync();
    }
}
