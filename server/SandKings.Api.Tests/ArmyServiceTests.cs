using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class ArmyServiceTests
{
    private static async Task<(SandKingsDbContext Db, ArmyService Service, Guid PlayerId)> CreateFixtureAsync(long gold = 1000)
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
            DisplayName = $"Army-{Guid.NewGuid():N}"[..32],
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        db.Resources.Add(new PlayerResources
        {
            PlayerId = playerId,
            Gold = gold,
            Food = 1000,
            Stone = 1000,
            Wood = 1000,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        db.UnitDefinitions.Add(new UnitDefinition
        {
            Id = "unit.test",
            SchemaVersion = 1,
            GoldCost = 100,
            FoodCost = 10,
            WoodCost = 0,
            StoneCost = 0,
            TrainingSecondsPerUnit = 60,
            Attack = 10,
            Defense = 5,
            Health = 20
        });
        await db.SaveChangesAsync();

        var service = new ArmyService(db, new ResourceEconomyService(db));
        return (db, service, playerId);
    }

    [Fact]
    public async Task TrainingCountMustBePositive()
    {
        var (db, service, playerId) = await CreateFixtureAsync();

        var result = await service.StartTrainingAsync(playerId,
            new ArmyTrainingRequest(Guid.NewGuid(), "unit.test", 0));

        Assert.False(result.Applied);
        Assert.Equal(0, await db.ArmyTrainingQueues.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task InsufficientGoldRejectsTraining()
    {
        var (db, service, playerId) = await CreateFixtureAsync(50);

        var result = await service.StartTrainingAsync(playerId,
            new ArmyTrainingRequest(Guid.NewGuid(), "unit.test", 2));

        Assert.False(result.Applied);
        Assert.Equal(0, await db.ArmyTrainingQueues.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task TrainingCreatesQueueAndDeductsResources()
    {
        var (db, service, playerId) = await CreateFixtureAsync(1000);

        var result = await service.StartTrainingAsync(playerId,
            new ArmyTrainingRequest(Guid.NewGuid(), "unit.test", 2));

        Assert.True(result.Applied);
        Assert.NotNull(result.Queue);
        Assert.Equal("training", result.Queue.Status);
        Assert.Equal(800, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        Assert.Equal(980, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Food).SingleAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task CompletingBeforeTimeIsRejected()
    {
        var (db, service, playerId) = await CreateFixtureAsync(1000);
        var started = await service.StartTrainingAsync(playerId,
            new ArmyTrainingRequest(Guid.NewGuid(), "unit.test", 2));

        var completed = await service.CompleteTrainingAsync(playerId, started.Queue!.Id);

        Assert.False(completed.Applied);
        Assert.Equal(0, await db.PlayerArmies.CountAsync());
        await db.DisposeAsync();
    }
}
