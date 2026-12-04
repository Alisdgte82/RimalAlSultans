using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class EventManagementServiceTests
{
    private static async Task<(SandKingsDbContext Db, EventManagementService Service, GameEventDefinition Event, Guid PlayerId)> CreateFixtureAsync(
        EventStatus status,
        DateTimeOffset now)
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
            DisplayName = $"Event-{Guid.NewGuid():N}"[..32],
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        });

        var gameEvent = new GameEventDefinition
        {
            Id = Guid.NewGuid(),
            ContentId = $"event.test_{Guid.NewGuid():N}",
            SchemaVersion = 1,
            ContentVersion = 1,
            Status = status,
            StartsAtUtc = now.AddHours(-1),
            EndsAtUtc = now.AddHours(1),
            TimeZoneId = "UTC",
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.GameEvents.Add(gameEvent);
        await db.SaveChangesAsync();
        return (db, new EventManagementService(db), gameEvent, playerId);
    }

    [Fact]
    public async Task JoinIsAcceptedOnlyWhileEventIsOpen()
    {
        var now = DateTimeOffset.UtcNow;
        var (db, service, gameEvent, playerId) = await CreateFixtureAsync(EventStatus.Scheduled, now);
        gameEvent.StartsAtUtc = now.AddHours(-1);
        gameEvent.EndsAtUtc = now.AddHours(1);

        var participation = await service.JoinAsync(gameEvent.Id, playerId);

        Assert.NotNull(participation);
        Assert.Equal(0, participation.Score);
        await db.DisposeAsync();
    }

    [Fact]
    public async Task RepeatedJoinReturnsExistingParticipation()
    {
        var now = DateTimeOffset.UtcNow;
        var (db, service, gameEvent, playerId) = await CreateFixtureAsync(EventStatus.Open, now);

        var first = await service.JoinAsync(gameEvent.Id, playerId);
        var repeated = await service.JoinAsync(gameEvent.Id, playerId);

        Assert.NotNull(first);
        Assert.NotNull(repeated);
        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.EventParticipations.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public async Task RepeatedRewardClaimIsPrevented()
    {
        var now = DateTimeOffset.UtcNow;
        var (db, service, gameEvent, playerId) = await CreateFixtureAsync(EventStatus.Open, now);
        var operationId = Guid.NewGuid();

        var first = await service.ClaimRewardAsync(gameEvent.Id, playerId, operationId, "reward.test", default);
        var repeated = await service.ClaimRewardAsync(gameEvent.Id, playerId, operationId, "reward.test", default);

        Assert.NotNull(first);
        Assert.NotNull(repeated);
        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.EventRewardClaims.CountAsync());
        await db.DisposeAsync();
    }

    [Fact]
    public void ServerResolveStatusUsesServerTime()
    {
        var now = DateTimeOffset.UtcNow;
        var gameEvent = new GameEventDefinition
        {
            Status = EventStatus.Open,
            StartsAtUtc = now.AddHours(-1),
            EndsAtUtc = now.AddHours(-0.5)
        };
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        using var db = new SandKingsDbContext(options);
        var service = new EventManagementService(db);

        Assert.Equal(EventStatus.Settling, service.ResolveStatus(gameEvent, now));
    }
}
