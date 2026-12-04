using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class BattleReportService(SandKingsDbContext db)
{
    public async Task<BattleReport> ResolveAndSaveAsync(BattleSnapshot snapshot, BattleResult result, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var existing = await db.BattleReports
            .AsNoTracking()
            .FirstOrDefaultAsync(report => report.BattleId == snapshot.BattleId || report.OperationId == snapshot.OperationId,
                cancellationToken);
        if (existing is not null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return existing;
        }

        var report = new BattleReport
        {
            Id = Guid.NewGuid(),
            BattleId = snapshot.BattleId,
            OperationId = snapshot.OperationId,
            AttackerPlayerId = snapshot.AttackerPlayerId,
            DefenderPlayerId = snapshot.DefenderPlayerId,
            TargetId = snapshot.TargetId,
            SnapshotJson = JsonSerializer.Serialize(snapshot),
            ResultJson = JsonSerializer.Serialize(result),
            ResultHash = result.ResultHash,
            AlgorithmVersion = result.AlgorithmVersion,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        db.BattleReports.Add(report);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return report;
    }

    public Task<BattleReport?> GetAsync(Guid battleId, CancellationToken cancellationToken = default)
        => db.BattleReports.AsNoTracking().FirstOrDefaultAsync(report => report.BattleId == battleId, cancellationToken);
}
