namespace SandKings.Api.Models;

public sealed class EventParticipation
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid PlayerId { get; set; }
    public long Score { get; set; }
    public DateTimeOffset JoinedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
