using Microsoft.EntityFrameworkCore;
using SandKings.Api.Data;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class EventManagementService(SandKingsDbContext db) : IEventManagementService
{
    public EventStatus ResolveStatus(GameEventDefinition gameEvent, DateTimeOffset utcNow)
    {
        if (gameEvent.Status is EventStatus.Closed or EventStatus.Archived)
            return gameEvent.Status;

        if (utcNow < gameEvent.StartsAtUtc)
            return EventStatus.Scheduled;
        if (utcNow <= gameEvent.EndsAtUtc)
            return EventStatus.Open;
        return EventStatus.Settling;
    }

    public async Task<EventParticipation?> JoinAsync(
        Guid eventId,
        Guid playerId,
        CancellationToken cancellationToken = default)
    {
        var gameEvent = await db.GameEvents.FirstOrDefaultAsync(item => item.Id == eventId, cancellationToken);
        if (gameEvent is null)
            return null;

        var now = DateTimeOffset.UtcNow;
        if (ResolveStatus(gameEvent, now) != EventStatus.Open)
            return null;

        var existing = await db.EventParticipations
            .FirstOrDefaultAsync(item => item.EventId == eventId && item.PlayerId == playerId, cancellationToken);
        if (existing is not null)
            return existing;

        var participation = new EventParticipation
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            PlayerId = playerId,
            Score = 0,
            JoinedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.EventParticipations.Add(participation);
        await db.SaveChangesAsync(cancellationToken);
        return participation;
    }

    public async Task<EventRewardClaim?> ClaimRewardAsync(
        Guid eventId,
        Guid playerId,
        Guid operationId,
        string rewardRuleId,
        CancellationToken cancellationToken = default)
    {
        if (operationId == Guid.Empty || string.IsNullOrWhiteSpace(rewardRuleId))
            return null;

        var gameEvent = await db.GameEvents.FirstOrDefaultAsync(item => item.Id == eventId, cancellationToken);
        if (gameEvent is null)
            return null;

        var now = DateTimeOffset.UtcNow;
        if (ResolveStatus(gameEvent, now) != EventStatus.Open && ResolveStatus(gameEvent, now) != EventStatus.Settling)
            return null;

        var existingByOperation = await db.EventRewardClaims
            .FirstOrDefaultAsync(item => item.OperationId == operationId, cancellationToken);
        if (existingByOperation is not null)
            return existingByOperation;

        var existingByRule = await db.EventRewardClaims
            .FirstOrDefaultAsync(item => item.EventId == eventId &&
                                         item.PlayerId == playerId &&
                                         item.RewardRuleId == rewardRuleId,
                cancellationToken);
        if (existingByRule is not null)
            return existingByRule;

        var claim = new EventRewardClaim
        {
            Id = Guid.NewGuid(),
            OperationId = operationId,
            EventId = eventId,
            PlayerId = playerId,
            RewardRuleId = rewardRuleId,
            ClaimedAtUtc = now
        };

        db.EventRewardClaims.Add(claim);
        await db.SaveChangesAsync(cancellationToken);
        return claim;
    }
}
