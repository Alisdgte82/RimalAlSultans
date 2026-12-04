using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class BattleEngine : IBattleEngine
{
    public const string AlgorithmVersion = "1.0-test";

    public BattleResult Resolve(BattleSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var attackerPower = snapshot.Attacker.Attack + snapshot.Attacker.Health / 10 + snapshot.Attacker.UnitCount;
        var defenderPower = snapshot.Defender.Attack + snapshot.Defender.Defense + snapshot.Defender.Health / 10;
        var seedAdjustment = (long)((snapshot.Seed % 21) - 10);
        var attackerScore = attackerPower + seedAdjustment;
        var defenderScore = defenderPower - seedAdjustment;

        var phases = new List<BattlePhaseResult>
        {
            new("deployment", "committed", snapshot.Attacker.UnitCount, snapshot.Defender.UnitCount),
            new("clash", attackerScore >= defenderScore ? "attacker-advantage" : "defender-advantage", snapshot.Attacker.UnitCount, snapshot.Defender.UnitCount)
        };

        var attackerWon = attackerScore >= defenderScore;
        var attackerLosses = attackerWon ? Math.Max(0, snapshot.Attacker.UnitCount / 5) : snapshot.Attacker.UnitCount;
        var defenderLosses = attackerWon ? snapshot.Defender.UnitCount : Math.Max(0, snapshot.Defender.UnitCount / 5);
        var goldLoot = attackerWon ? checked((long)(snapshot.Defender.Defense * 0.25)) : 0;

        var result = new BattleResult(
            snapshot.BattleId,
            attackerWon,
            attackerLosses,
            defenderLosses,
            goldLoot,
            attackerWon ? 100 : 20,
            phases,
            AlgorithmVersion,
            snapshot.Seed,
            string.Empty);

        var json = JsonSerializer.Serialize(result);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))).ToLowerInvariant();

        return result with { ResultHash = hash };
    }
}
