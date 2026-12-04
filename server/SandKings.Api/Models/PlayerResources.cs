namespace SandKings.Api.Models;

public sealed class PlayerResources
{
    public Guid PlayerId { get; set; }
    public long Gold { get; set; }
    public long Food { get; set; }
    public long Stone { get; set; }
    public long Wood { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}
