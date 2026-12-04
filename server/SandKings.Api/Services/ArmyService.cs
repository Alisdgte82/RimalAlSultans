using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class ArmyService(SandKingsDbContext db, IResourceEconomyService resources) : IArmyService
{
    public async Task<ArmyTrainingResult> StartTrainingAsync(
        Guid playerId,
        ArmyTrainingRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.OperationId == Guid.Empty)
            return new ArmyTrainingResult(false, "OperationId is required.", null);
        if (request.Count <= 0)
            return new ArmyTrainingResult(false, "Training count must be positive.", null);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var existingQueue = await db.ArmyTrainingQueues
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.OperationId == request.OperationId && item.PlayerId == playerId, cancellationToken);
        if (existingQueue is not null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ArmyTrainingResult(false, "Operation already applied.", existingQueue);
        }

        var unit = await db.UnitDefinitions
            .FirstOrDefaultAsync(item => item.Id == request.UnitDefinitionId, cancellationToken);
        if (unit is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ArmyTrainingResult(false, "Unit definition not found.", null);
        }

        var goldCost = checked(unit.GoldCost * request.Count);
        var foodCost = checked(unit.FoodCost * request.Count);
        var woodCost = checked(unit.WoodCost * request.Count);
        var stoneCost = checked(unit.StoneCost * request.Count);

        var costs = new[]
        {
            (ResourceId.Gold, goldCost),
            (ResourceId.Food, foodCost),
            (ResourceId.Wood, woodCost),
            (ResourceId.Stone, stoneCost)
        };

        foreach (var (resourceId, cost) in costs)
        {
            if (cost <= 0)
                continue;

            var operation = await resources.ApplyMutationAsync(playerId, new ResourceMutationRequest(
                Guid.NewGuid(), resourceId, -cost, "army.training.start", null, request.OperationId), cancellationToken);
            if (!operation.Applied)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new ArmyTrainingResult(false, operation.Error, null);
            }
        }

        var now = DateTimeOffset.UtcNow;
        var queue = new ArmyTrainingQueue
        {
            Id = Guid.NewGuid(),
            OperationId = request.OperationId,
            PlayerId = playerId,
            UnitDefinitionId = unit.Id,
            Count = request.Count,
            Status = "training",
            CompletesAtUtc = now.AddSeconds(checked(unit.TrainingSecondsPerUnit * request.Count)),
            CreatedAtUtc = now
        };

        db.ArmyTrainingQueues.Add(queue);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new ArmyTrainingResult(true, null, queue);
    }

    public async Task<ArmyTrainingResult> CompleteTrainingAsync(
        Guid playerId,
        Guid queueId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var queue = await db.ArmyTrainingQueues
            .FirstOrDefaultAsync(item => item.Id == queueId && item.PlayerId == playerId, cancellationToken);
        if (queue is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ArmyTrainingResult(false, "Training queue not found.", null);
        }

        if (queue.Status != "training")
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ArmyTrainingResult(false, "Training queue is already complete.", queue);
        }

        if (DateTimeOffset.UtcNow < queue.CompletesAtUtc)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new ArmyTrainingResult(false, "Training is not complete.", queue);
        }

        var army = await db.PlayerArmies
            .FirstOrDefaultAsync(item => item.PlayerId == playerId && item.UnitDefinitionId == queue.UnitDefinitionId, cancellationToken);
        if (army is null)
        {
            army = new PlayerArmy
            {
                Id = Guid.NewGuid(),
                PlayerId = playerId,
                UnitDefinitionId = queue.UnitDefinitionId,
                Count = queue.Count,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };
            db.PlayerArmies.Add(army);
        }
        else
        {
            army.Count = checked(army.Count + queue.Count);
            army.UpdatedAtUtc = DateTimeOffset.UtcNow;
        }

        queue.Status = "complete";
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new ArmyTrainingResult(true, null, queue);
    }
}
