using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class BuildingService(SandKingsDbContext db, IResourceEconomyService resources) : IBuildingService
{
    public async Task<BuildingUpgradeResult> StartUpgradeAsync(
        Guid playerId,
        BuildingUpgradeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.OperationId == Guid.Empty)
            return new BuildingUpgradeResult(false, "OperationId is required.", null);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var building = await db.PlayerBuildings
            .FirstOrDefaultAsync(item => item.Id == request.BuildingId && item.PlayerId == playerId, cancellationToken);
        if (building is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building not found.", null);
        }

        if (building.Status != "ready")
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building is already upgrading or unavailable.", building);
        }

        var definition = await db.BuildingDefinitions
            .FirstOrDefaultAsync(item => item.Id == building.BuildingDefinitionId, cancellationToken);
        if (definition is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building definition not found.", null);
        }

        if (building.Level >= definition.MaxLevel)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building is at maximum level.", building);
        }

        var levelMultiplier = checked(building.Level + 1L);
        var gold = checked(definition.BaseGoldCost * levelMultiplier);
        var food = checked(definition.BaseFoodCost * levelMultiplier);
        var stone = checked(definition.BaseStoneCost * levelMultiplier);
        var wood = checked(definition.BaseWoodCost * levelMultiplier);

        var mutations = new[]
        {
            (ResourceId.Gold, gold),
            (ResourceId.Food, food),
            (ResourceId.Stone, stone),
            (ResourceId.Wood, wood)
        };

        foreach (var (resourceId, cost) in mutations)
        {
            if (cost <= 0)
                continue;

            var result = await resources.ApplyMutationAsync(playerId, new ResourceMutationRequest(
                Guid.NewGuid(), resourceId, -cost, "building.upgrade.start", building.Id, request.OperationId), cancellationToken);
            if (!result.Applied)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BuildingUpgradeResult(false, result.Error, building);
            }
        }

        building.Status = "upgrading";
        building.OperationId = request.OperationId;
        building.CompletesAtUtc = DateTimeOffset.UtcNow.AddSeconds(definition.BaseBuildSeconds * levelMultiplier);
        building.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new BuildingUpgradeResult(true, null, building);
    }

    public async Task<BuildingUpgradeResult> CompleteUpgradeAsync(
        Guid playerId,
        Guid buildingId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var building = await db.PlayerBuildings
            .FirstOrDefaultAsync(item => item.Id == buildingId && item.PlayerId == playerId, cancellationToken);
        if (building is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building not found.", null);
        }

        if (building.Status != "upgrading" || building.CompletesAtUtc is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building is not upgrading.", building);
        }

        if (DateTimeOffset.UtcNow < building.CompletesAtUtc.Value)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BuildingUpgradeResult(false, "Building upgrade is not complete.", building);
        }

        building.Level += 1;
        building.Status = "ready";
        building.CompletesAtUtc = null;
        building.OperationId = null;
        building.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new BuildingUpgradeResult(true, null, building);
    }
}
