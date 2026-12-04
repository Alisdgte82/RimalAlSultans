namespace SandKings.Api.Models;

public sealed record StatSnapshot(
    long Attack,
    long Defense,
    long Health,
    IReadOnlyList<StatSource> Sources,
    string AlgorithmVersion);
