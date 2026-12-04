namespace SandKings.Api.Models;

public sealed class BuildingDefinition
{
    public string Id { get; set; } = string.Empty;
    public int SchemaVersion { get; set; }
    public int MaxLevel { get; set; }
    public long BaseGoldCost { get; set; }
    public long BaseFoodCost { get; set; }
    public long BaseStoneCost { get; set; }
    public long BaseWoodCost { get; set; }
    public int BaseBuildSeconds { get; set; }
}
