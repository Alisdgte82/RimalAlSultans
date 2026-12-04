namespace SandKings.Api.Models;

public sealed class GameEventDefinition
{
    public Guid Id { get; set; }
    public string ContentId { get; set; } = string.Empty;
    public int SchemaVersion { get; set; }
    public int ContentVersion { get; set; }
    public EventStatus Status { get; set; }
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public string TimeZoneId { get; set; } = "UTC";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
