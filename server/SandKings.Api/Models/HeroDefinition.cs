namespace SandKings.Api.Models;

public sealed class HeroDefinition
{
    public string Id { get; set; } = string.Empty;
    public int SchemaVersion { get; set; }
    public int Rarity { get; set; }
    public int MaxLevel { get; set; }
    public long BaseAttack { get; set; }
    public long BaseDefense { get; set; }
    public long BaseHealth { get; set; }
}
