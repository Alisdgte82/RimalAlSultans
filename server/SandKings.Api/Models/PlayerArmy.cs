namespace SandKings.Api.Models;

public sealed class PlayerArmy
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public string UnitDefinitionId { get; set; } = string.Empty;
    public long Count { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
