namespace SandKings.Api.Models;

public sealed class PlayerBuilding
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public string BuildingDefinitionId { get; set; } = string.Empty;
    public int Level { get; set; }
    public string Status { get; set; } = "ready";
    public DateTimeOffset? CompletesAtUtc { get; set; }
    public Guid? OperationId { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
