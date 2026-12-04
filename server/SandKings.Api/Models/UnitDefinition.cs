namespace SandKings.Api.Models;

public sealed class UnitDefinition
{
    public string Id { get; set; } = string.Empty;
    public int SchemaVersion { get; set; }
    public long GoldCost { get; set; }
    public long FoodCost { get; set; }
    public long WoodCost { get; set; }
    public long StoneCost { get; set; }
    public int TrainingSecondsPerUnit { get; set; }
    public long Attack { get; set; }
    public long Defense { get; set; }
    public long Health { get; set; }
}
