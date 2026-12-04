using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class HeroUpgradeServiceTests
{
    private static async Task<(SandKingsDbContext Db, HeroService Hero, Guid PlayerId, PlayerHero HeroModel)> CreateFixtureAsync(long gold = 500)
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
            DisplayName = $"Hero-{Guid.NewGuid():N}"[..32],
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });
        db.Resources.Add(new PlayerResources
        {
            PlayerId = playerId,
            Gold = gold,
            Food = 500,
            Stone = 250,
            Wood = 250,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        var definition = new HeroDefinition
        {
            Id = "hero.test",
            SchemaVersion = 1,
            Rarity = 1,
            MaxLevel = 10,
            BaseAttack = 100,
            BaseDefense = 80,
            BaseHealth = 500
        };
        db.HeroDefinitions.Add(definition);

        var hero = new PlayerHero
        {
            Id = Guid.NewGuid(),
            PlayerId = playerId,
            HeroDefinitionId = definition.Id,
            Level = 1,
            Experience = 0,
            Stars = 1,
            StatAlgorithmVersion = "1.0",
            Attack = 100,
            Defense = 80,
            Health = 500,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };
        db.PlayerHeroes.Add(hero);
        await db.SaveChangesAsync();

        var resources = new ResourceEconomyService(db);
        var statEngine = new StatCalculationEngine();
        var heroService = new HeroService(db, resources, statEngine);
        return (db, heroService, playerId, hero);
    }

    [Fact]
    public async Task UpgradeDeductsGoldAndUpdatesHeroStats()
    {
        var (db, service, playerId, hero) = await CreateFixtureAsync(500);

        var result = await service.UpgradeAsync(playerId, new HeroUpgradeRequest(Guid.NewGuid(), hero.Id));

        Assert.True(result.Applied);
        Assert.NotNull(result.Hero);
        Assert.Equal(2, result.Hero.Level);
        Assert.Equal(300, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        Assert.Equal(1, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task InsufficientGoldRejectsUpgradeWithoutChangingHero()
    {
        var (db, service, playerId, hero) = await CreateFixtureAsync(100);

        var result = await service.UpgradeAsync(playerId, new HeroUpgradeRequest(Guid.NewGuid(), hero.Id));

        Assert.False(result.Applied);
        Assert.Equal(1, hero.Level);
        Assert.Equal(100, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        Assert.Equal(0, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task RepeatedOperationDoesNotUpgradeOrDeductAgain()
    {
        var (db, service, playerId, hero) = await CreateFixtureAsync(500);
        var operationId = Guid.NewGuid();

        var first = await service.UpgradeAsync(playerId, new HeroUpgradeRequest(operationId, hero.Id));
        var repeated = await service.UpgradeAsync(playerId, new HeroUpgradeRequest(operationId, hero.Id));

        Assert.True(first.Applied);
        Assert.False(repeated.Applied);
        Assert.Equal(2, await db.PlayerHeroes.Select(x => x.Level).SingleAsync());
        Assert.Equal(300, await db.Resources.Where(x => x.PlayerId == playerId).Select(x => x.Gold).SingleAsync());
        Assert.Equal(1, await db.ResourceLedgerEntries.CountAsync());
        await db.DisposeAsync();
    }
}
