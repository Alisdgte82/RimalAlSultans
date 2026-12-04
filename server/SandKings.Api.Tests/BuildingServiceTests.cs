using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class BuildingServiceTests
{
    private static async Task<(SandKingsDbContext Db, BuildingService Service, Guid PlayerId, PlayerBuilding Building)> CreateFixtureAsync(long gold = 500)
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
            DisplayName = $"Build-{Guid.NewGuid():N}"[..32],
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        db.Resources.Add(new PlayerResources
        {
            PlayerId = playerId,
            Gold = gold,
            Food = 500,
            Stone = 500,
            Wood = 500,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        db.BuildingDefinitions.Add(new BuildingDefinition
        {
            Id = "building.test",
            SchemaVersion = 1,
            MaxLevel = 10,
            BaseGoldCost = 100,
            BaseFoodCost = 0,
            BaseStoneCost = 0,
            BaseWoodCost = 0,
            BaseBuildSeconds = 60
        });

        var building = new PlayerBuilding
        {
            Id = Guid.NewGuid(),
            PlayerId = playerId,
            BuildingDefinitionId = "building.test",
            Level = 1,
            Status = "ready",
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        db.PlayerBuildings.Add(building);
        await db.SaveChangesAsync();

        var service = new BuildingService(db, new ResourceEconomyService(db));
        return (db, service, playerId, building);
    }

    [Fact]
    public async Task StartUpgradeDeductsGoldAndSchedulesCompletion()
    {
        var (db, service, playerId, building) = await CreateFixtureAsync(500);

        var result = await service.StartUpgradeAsync(playerId,
            new BuildingUpgradeRequest(Guid.NewGuid(), building.Id));

        Assert.True(result.Applied);
        Assert.Equal("upgrading", result.Building?.Status);
        Assert.NotNull(result.Building?.CompletesAtUtc);
        Assert.Equal(300, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task InsufficientGoldRejectsStart()
    {
        var (db, service, playerId, building) = await CreateFixtureAsync(100);

        var result = await service.StartUpgradeAsync(playerId,
            new BuildingUpgradeRequest(Guid.NewGuid(), building.Id));

        Assert.False(result.Applied);
        Assert.Equal("ready", building.Status);
        Assert.Equal(100, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task CompleteBeforeTimeIsRejected()
    {
        var (db, service, playerId, building) = await CreateFixtureAsync(500);
        await service.StartUpgradeAsync(playerId,
            new BuildingUpgradeRequest(Guid.NewGuid(), building.Id));

        var result = await service.CompleteUpgradeAsync(playerId, building.Id);

        Assert.False(result.Applied);
        Assert.Equal(1, building.Level);
        await db.DisposeAsync();
    }
}
