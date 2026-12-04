using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class BattleResolutionService(
    SandKingsDbContext db,
    IBattleEngine engine,
    IResourceEconomyService resources,
    BattleReportService reports) : IBattleResolutionService
{
    public async Task<(BattleResult Result, BattleReport Report)> ResolveAsync(
        BattleSnapshot snapshot,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var existing = await db.BattleReports
            .AsNoTracking()
            .FirstOrDefaultAsync(report => report.BattleId == snapshot.BattleId || report.OperationId == snapshot.OperationId,
                cancellationToken);
        if (existing is not null)
        {
            var existingResult = System.Text.Json.JsonSerializer.Deserialize<BattleResult>(existing.ResultJson)
                ?? throw new InvalidOperationException("Existing battle result is invalid.");
            await transaction.RollbackAsync(cancellationToken);
            return (existingResult, existing);
        }

        var result = engine.Resolve(snapshot);

        if (result.GoldLoot > 0)
        {
            var loot = await resources.ApplyMutationAsync(snapshot.AttackerPlayerId, new ResourceMutationRequest(
                snapshot.OperationId,
                ResourceId.Gold,
                result.GoldLoot,
                "battle.loot",
                snapshot.BattleId,
                snapshot.OperationId), cancellationToken);

            if (!loot.Applied)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new InvalidOperationException($"Could not apply battle loot: {loot.Error}");
            }
        }

        var report = await reports.ResolveAndSaveAsync(snapshot, result, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return (result, report);
    }
}
