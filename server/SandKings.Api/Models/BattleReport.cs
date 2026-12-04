namespace SandKings.Api.Models;

public sealed class BattleReport
{
    public Guid Id { get; set; }
    public Guid BattleId { get; set; }
    public Guid OperationId { get; set; }
    public Guid AttackerPlayerId { get; set; }
    public Guid DefenderPlayerId { get; set; }
    public Guid TargetId { get; set; }
    public string SnapshotJson { get; set; } = string.Empty;
    public string ResultJson { get; set; } = string.Empty;
    public string ResultHash { get; set; } = string.Empty;
    public string AlgorithmVersion { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
}
