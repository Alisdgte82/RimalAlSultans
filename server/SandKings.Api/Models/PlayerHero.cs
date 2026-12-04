namespace SandKings.Api.Models;

public sealed class PlayerHero
{
    public Guid Id { get; set; }
    public Guid PlayerId { get; set; }
    public string HeroDefinitionId { get; set; } = string.Empty;
    public int Level { get; set; }
    public long Experience { get; set; }
    public int Stars { get; set; }
    public string StatAlgorithmVersion { get; set; } = "1.0";
    public long Attack { get; set; }
    public long Defense { get; set; }
    public long Health { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
