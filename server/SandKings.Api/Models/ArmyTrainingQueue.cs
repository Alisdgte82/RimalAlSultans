namespace SandKings.Api.Models;

public sealed class ArmyTrainingQueue
{
    public Guid Id { get; set; }
    public Guid OperationId { get; set; }
    public Guid PlayerId { get; set; }
    public string UnitDefinitionId { get; set; } = string.Empty;
    public long Count { get; set; }
    public string Status { get; set; } = "training";
    public DateTimeOffset CompletesAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
