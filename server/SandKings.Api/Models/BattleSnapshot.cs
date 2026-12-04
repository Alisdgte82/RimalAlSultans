namespace SandKings.Api.Models;

public sealed record BattleSnapshot(
    Guid OperationId,
    Guid BattleId,
    Guid AttackerPlayerId,
    Guid DefenderPlayerId,
    Guid TargetId,
    BattleSideSnapshot Attacker,
    BattleSideSnapshot Defender,
    string AlgorithmVersion,
    ulong Seed,
    DateTimeOffset PreparedAtUtc);
