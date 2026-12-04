using SandKings.Api.Models;

namespace SandKings.Api.Services;

public sealed class StatCalculationEngine : IStatCalculationEngine
{
    public const string AlgorithmVersion = "1.0";

    public StatSnapshot Calculate(HeroDefinition definition, int level, IReadOnlyList<StatSource> sources)
    {
        var levelGain = Math.Max(0, level - 1);
        var baseAttack = definition.BaseAttack + levelGain * 10;
        var baseDefense = definition.BaseDefense + levelGain * 8;
        var baseHealth = definition.BaseHealth + levelGain * 50;

        var ordered = sources.OrderBy(source => source.Priority).ThenBy(source => source.SourceId).ToList();

        foreach (var source in ordered)
        {
            baseAttack = Apply(baseAttack, source, "attack");
            baseDefense = Apply(baseDefense, source, "defense");
            baseHealth = Apply(baseHealth, source, "health");
        }

        return new StatSnapshot(
            Math.Max(0, baseAttack),
            Math.Max(0, baseDefense),
            Math.Max(0, baseHealth),
            ordered,
            AlgorithmVersion);
    }

    private static long Apply(long value, StatSource source, string statId)
    {
        if (!string.Equals(source.StatId, statId, StringComparison.Ordinal))
            return value;

        var relative = checked((long)Math.Round(value * source.RelativeValue));
        return checked(value + source.FlatValue + relative);
    }
}
