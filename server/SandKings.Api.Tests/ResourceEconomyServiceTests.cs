using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class ResourceEconomyServiceTests
{
    private static async Task<(SandKingsDbContext Db, ResourceEconomyService Service, Guid PlayerId)> CreateFixtureAsync()
    {
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var db = new SandKingsDbContext(options);
        var playerId = Guid.NewGuid();
        db.Players.Add(new PlayerProfile
        {
            Id = playerId,
            DisplayName = $"Test-{Guid.NewGuid():N}"[..32],
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        db.Resources.Add(new PlayerResources
        {
            PlayerId = playerId,
            Gold = 500,
            Food = 500,
            Stone = 250,
            Wood = 250,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();

        return (db, new ResourceEconomyService(db), playerId);
    }

    [Fact]
    public async Task ApplyingPositiveMutationCreatesLedgerEntry()
    {
        var (db, service, playerId) = await CreateFixtureAsync();
        var operationId = Guid.NewGuid();

        var result = await service.ApplyMutationAsync(playerId, new ResourceMutationRequest(
            operationId, ResourceId.Gold, 100, "test.reward", null, null));

        Assert.True(result.Applied);
        Assert.Equal(600, result.Balance);
        Assert.Equal(1, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task NegativeBalanceIsRejectedWithoutLedgerEntry()
    {
        var (db, service, playerId) = await CreateFixtureAsync();

        var result = await service.ApplyMutationAsync(playerId, new ResourceMutationRequest(
            Guid.NewGuid(), ResourceId.Gold, -501, "test.purchase", null, null));

        Assert.False(result.Applied);
        Assert.Equal(500, result.Balance);
        Assert.Equal(0, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task RepeatingOperationIdDoesNotCreateDuplicateLedgerEntry()
    {
        var (db, service, playerId) = await CreateFixtureAsync();
        var operationId = Guid.NewGuid();
        var request = new ResourceMutationRequest(operationId, ResourceId.Food, 50, "test.production", null, null);

        var first = await service.ApplyMutationAsync(playerId, request);
        var repeated = await service.ApplyMutationAsync(playerId, request);

        Assert.True(first.Applied);
        Assert.False(repeated.Applied);
        Assert.Equal(1, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }
}
