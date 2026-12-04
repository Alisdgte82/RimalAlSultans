namespace SandKings.Api.Models;

public sealed record BattlePhaseResult(string Phase, string Outcome, long AttackerRemaining, long DefenderRemaining);

public sealed record BattleResult(
    Guid BattleId,
    bool AttackerWon,
    long AttackerLosses,
    long DefenderLosses,
    long GoldLoot,
    long AttackerExperience,
    IReadOnlyList<BattlePhaseResult> Phases,
    string AlgorithmVersion,
    ulong Seed,
    string ResultHash);
