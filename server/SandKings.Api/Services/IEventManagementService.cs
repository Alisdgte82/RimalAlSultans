using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IEventManagementService
{
    Task<EventParticipation?> JoinAsync(Guid eventId, Guid playerId, CancellationToken cancellationToken = default);
    Task<EventRewardClaim?> ClaimRewardAsync(Guid eventId, Guid playerId, Guid operationId, string rewardRuleId, CancellationToken cancellationToken = default);
    EventStatus ResolveStatus(GameEventDefinition gameEvent, DateTimeOffset utcNow);
}
