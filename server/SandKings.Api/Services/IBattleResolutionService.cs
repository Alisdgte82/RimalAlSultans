using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IBattleResolutionService
{
    Task<(BattleResult Result, BattleReport Report)> ResolveAsync(BattleSnapshot snapshot, CancellationToken cancellationToken = default);
}
