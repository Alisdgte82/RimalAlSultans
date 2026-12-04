using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IHeroService
{
    Task<HeroUpgradeResult> UpgradeAsync(Guid playerId, HeroUpgradeRequest request, CancellationToken cancellationToken = default);
}
