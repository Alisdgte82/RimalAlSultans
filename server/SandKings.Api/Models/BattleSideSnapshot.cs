namespace SandKings.Api.Models;

public sealed record BattleSideSnapshot(
    Guid PlayerId,
    int UnitCount,
    long Attack,
    long Defense,
    long Health,
    string[] HeroIds,
    string AlgorithmVersion,
    string SourceHash);
