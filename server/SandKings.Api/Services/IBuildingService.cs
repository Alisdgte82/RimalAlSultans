using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IBuildingService
{
    Task<BuildingUpgradeResult> StartUpgradeAsync(Guid playerId, BuildingUpgradeRequest request, CancellationToken cancellationToken = default);
    Task<BuildingUpgradeResult> CompleteUpgradeAsync(Guid playerId, Guid buildingId, CancellationToken cancellationToken = default);
}
