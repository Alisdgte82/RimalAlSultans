using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class HeroService(
    SandKingsDbContext db,
    IResourceEconomyService resources,
    IStatCalculationEngine statEngine) : IHeroService
{
    public async Task<HeroUpgradeResult> UpgradeAsync(
        Guid playerId,
        HeroUpgradeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.OperationId == Guid.Empty)
            return new HeroUpgradeResult(false, "OperationId is required.", null);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var hero = await db.PlayerHeroes
            .FirstOrDefaultAsync(item => item.Id == request.HeroId && item.PlayerId == playerId, cancellationToken);
        if (hero is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new HeroUpgradeResult(false, "Hero not found.", null);
        }

        var definition = await db.HeroDefinitions
            .FirstOrDefaultAsync(item => item.Id == hero.HeroDefinitionId, cancellationToken);
        if (definition is null)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new HeroUpgradeResult(false, "Hero definition not found.", null);
        }

        if (hero.Level >= definition.MaxLevel)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new HeroUpgradeResult(false, "Hero is at maximum level.", null);
        }

        var cost = checked((hero.Level + 1) * 100L);
        var mutation = await resources.ApplyMutationAsync(playerId, new ResourceMutationRequest(
            request.OperationId,
            ResourceId.Gold,
            -cost,
            "hero.upgrade",
            hero.Id,
            null), cancellationToken);

        if (!mutation.Applied)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new HeroUpgradeResult(false, mutation.Error, hero);
        }

        hero.Level += 1;
        hero.Experience = 0;
        var snapshot = statEngine.Calculate(definition, hero.Level, []);
        hero.Attack = snapshot.Attack;
        hero.Defense = snapshot.Defense;
        hero.Health = snapshot.Health;
        hero.StatAlgorithmVersion = snapshot.AlgorithmVersion;
        hero.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new HeroUpgradeResult(true, null, hero);
    }
}
