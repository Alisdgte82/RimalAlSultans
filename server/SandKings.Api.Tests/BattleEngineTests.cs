using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class BattleEngineTests
{
    private static BattleSnapshot CreateSnapshot()
    {
        var attackerId = Guid.NewGuid();
        var defenderId = Guid.NewGuid();
        var battleId = Guid.NewGuid();

        return new BattleSnapshot(
            Guid.NewGuid(),
            battleId,
            attackerId,
            defenderId,
            Guid.NewGuid(),
            new BattleSideSnapshot(attackerId, 100, 120, 80, 500, ["hero.attacker"], "1.0", "attacker-source"),
            new BattleSideSnapshot(defenderId, 100, 100, 100, 500, ["hero.defender"], "1.0", "defender-source"),
            "1.0-test",
            42,
            DateTimeOffset.UtcNow);
    }

    [Fact]
    public void SameSnapshotAndSeedProduceSameResult()
    {
        var snapshot = CreateSnapshot();
        var engine = new BattleEngine();

        var first = engine.Resolve(snapshot);
        var second = engine.Resolve(snapshot);

        Assert.Equal(first.ResultHash, second.ResultHash);
        Assert.Equal(first.AttackerWon, second.AttackerWon);
        Assert.Equal(first.AttackerLosses, second.AttackerLosses);
        Assert.Equal(first.DefenderLosses, second.DefenderLosses);
    }

    [Fact]
    public async Task ReportIsStoredAndRepeatedSaveReturnsExistingReport()
    {
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var db = new SandKingsDbContext(options);
        var snapshot = CreateSnapshot();
        var result = new BattleEngine().Resolve(snapshot);
        var reports = new BattleReportService(db);

        var first = await reports.ResolveAndSaveAsync(snapshot, result);
        var repeated = await reports.ResolveAndSaveAsync(snapshot, result);

        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(1, await db.BattleReports.CountAsync());
        Assert.Equal(snapshot.BattleId, repeated.BattleId);
        Assert.Equal(result.ResultHash, repeated.ResultHash);
    }
}
