using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class ResourceEconomyService(SandKingsDbContext db) : IResourceEconomyService
{
    private const long DefaultMaxBalance = 1_000_000_000;

    public async Task<ResourceOperationResult> ApplyMutationAsync(
        Guid playerId,
        ResourceMutationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.OperationId == Guid.Empty)
            return new ResourceOperationResult(request.OperationId, false, "OperationId is required.", 0);
        if (string.IsNullOrWhiteSpace(request.ReasonCode))
            return new ResourceOperationResult(request.OperationId, false, "ReasonCode is required.", 0);

        var ownsTransaction = db.Database.CurrentTransaction is null;
        var transaction = ownsTransaction
            ? await db.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var existing = await db.ResourceLedgerEntries
            .AsNoTracking()
            .FirstOrDefaultAsync(entry => entry.OperationId == request.OperationId && entry.PlayerId == playerId,
                cancellationToken);

        if (existing is not null)
        {
            if (transaction is not null)
                await transaction.RollbackAsync(cancellationToken);
            if (transaction is not null)
                await transaction.DisposeAsync();
            return new ResourceOperationResult(request.OperationId, false, "Operation already applied.", existing.AfterBalance);
        }

        var resources = await db.Resources
            .FirstOrDefaultAsync(item => item.PlayerId == playerId, cancellationToken);

        if (resources is null)
        {
            if (transaction is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                await transaction.DisposeAsync();
            }
            return new ResourceOperationResult(request.OperationId, false, "Player resources not found.", 0);
        }

        var before = GetBalance(resources, request.ResourceId);
        var after = before + request.Delta;

        if (after < 0)
        {
            if (transaction is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                await transaction.DisposeAsync();
            }
            return new ResourceOperationResult(request.OperationId, false, "Resource balance cannot be negative.", before);
        }

        if (after > DefaultMaxBalance)
        {
            if (transaction is not null)
            {
                await transaction.RollbackAsync(cancellationToken);
                await transaction.DisposeAsync();
            }
            return new ResourceOperationResult(request.OperationId, false, "Resource balance exceeds storage limit.", before);
        }

        SetBalance(resources, request.ResourceId, after);
        resources.UpdatedAtUtc = DateTimeOffset.UtcNow;

        var ledger = new ResourceLedgerEntry
        {
            Id = Guid.NewGuid(),
            OperationId = request.OperationId,
            PlayerId = playerId,
            ResourceId = request.ResourceId,
            BeforeBalance = before,
            Delta = request.Delta,
            AfterBalance = after,
            ReasonCode = request.ReasonCode,
            SourceEntityId = request.SourceEntityId,
            CorrelationId = request.CorrelationId,
            OccurredAtUtc = DateTimeOffset.UtcNow
        };

        db.ResourceLedgerEntries.Add(ledger);
        await db.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
            await transaction.DisposeAsync();
        }

        return new ResourceOperationResult(request.OperationId, true, null, after);
    }

    public async Task<IReadOnlyList<ResourceLedgerEntry>> GetLedgerAsync(
        Guid playerId,
        CancellationToken cancellationToken = default)
    {
        return await db.ResourceLedgerEntries
            .AsNoTracking()
            .Where(entry => entry.PlayerId == playerId)
            .OrderByDescending(entry => entry.OccurredAtUtc)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    private static long GetBalance(PlayerResources resources, ResourceId resourceId) => resourceId switch
    {
        ResourceId.Gold => resources.Gold,
        ResourceId.Food => resources.Food,
        ResourceId.Stone => resources.Stone,
        ResourceId.Wood => resources.Wood,
        _ => throw new ArgumentOutOfRangeException(nameof(resourceId))
    };

    private static void SetBalance(PlayerResources resources, ResourceId resourceId, long balance)
    {
        switch (resourceId)
        {
            case ResourceId.Gold: resources.Gold = balance; break;
            case ResourceId.Food: resources.Food = balance; break;
            case ResourceId.Stone: resources.Stone = balance; break;
            case ResourceId.Wood: resources.Wood = balance; break;
            default: throw new ArgumentOutOfRangeException(nameof(resourceId));
        }
    }
}
