namespace SandKings.Api.Models;

public sealed class EventRewardClaim
{
    public Guid Id { get; set; }
    public Guid OperationId { get; set; }
    public Guid EventId { get; set; }
    public Guid PlayerId { get; set; }
    public string RewardRuleId { get; set; } = string.Empty;
    public DateTimeOffset ClaimedAtUtc { get; set; }
}
