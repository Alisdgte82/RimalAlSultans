using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IArmyService
{
    Task<ArmyTrainingResult> StartTrainingAsync(Guid playerId, ArmyTrainingRequest request, CancellationToken cancellationToken = default);
    Task<ArmyTrainingResult> CompleteTrainingAsync(Guid playerId, Guid queueId, CancellationToken cancellationToken = default);
}
