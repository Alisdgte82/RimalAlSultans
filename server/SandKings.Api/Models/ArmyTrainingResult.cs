namespace SandKings.Api.Models;

public sealed record ArmyTrainingResult(bool Applied, string? Error, ArmyTrainingQueue? Queue);
