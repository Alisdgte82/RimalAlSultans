namespace SandKings.Api.Models;

public sealed record HeroUpgradeResult(bool Applied, string? Error, PlayerHero? Hero);
