namespace SandKings.Api.Models;

public sealed record BuildingUpgradeResult(bool Applied, string? Error, PlayerBuilding? Building);
