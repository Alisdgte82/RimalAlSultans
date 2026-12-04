using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.InMemory;
using SandKings.Api.Data;
using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class BattleResolutionServiceTests
{
    [Fact]
    public async Task BattleLootAndReportAreAppliedOnce()
    {
        var options = new DbContextOptionsBuilder<SandKingsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var db = new SandKingsDbContext(options);
        var attackerId = Guid.NewGuid();
        var defenderId = Guid.NewGuid();

        db.Resources.Add(new PlayerResources
        {
            PlayerId = attackerId,
            Gold = 500,
            Food = 500,
            Stone = 250,
            Wood = 250,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        });

        await db.SaveChangesAsync();

        var snapshot = new BattleSnapshot(
            Guid.NewGuid(),
            Guid.NewGuid(),
            attackerId,
            defenderId,
            Guid.NewGuid(),
            new BattleSideSnapshot(attackerId, 100, 150, 100, 600, ["hero.attacker"], "1.0", "attacker"),
            new BattleSideSnapshot(defenderId, 100, 100, 100, 500, ["hero.defender"], "1.0", "defender"),
            "1.0-test",
            42,
            DateTimeOffset.UtcNow);

        var resolution = new BattleResolutionService(
            db,
            new BattleEngine(),
            new ResourceEconomyService(db),
            new BattleReportService(db));

        var first = await resolution.ResolveAsync(snapshot);
        var repeated = await resolution.ResolveAsync(snapshot);

        Assert.Equal(first.Result.ResultHash, repeated.Result.ResultHash);
        Assert.Equal(first.Report.Id, repeated.Report.Id);

        var gold = await db.Resources.Where(item => item.PlayerId == attackerId).Select(item => item.Gold).SingleAsync();
        Assert.Equal(525, gold);
        Assert.Equal(1, await db.ResourceLedgerEntries.CountAsync());
        Assert.Equal(1, await db.BattleReports.CountAsync());
    }
}
