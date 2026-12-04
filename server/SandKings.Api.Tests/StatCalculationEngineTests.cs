using SandKings.Api.Models;
using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class StatCalculationEngineTests
{
    [Fact]
    public void LevelAndSourcesAreAppliedByPriority()
    {
        var engine = new StatCalculationEngine();
        var definition = new HeroDefinition
        {
            Id = "hero.test",
            SchemaVersion = 1,
            BaseAttack = 100,
            BaseDefense = 80,
            BaseHealth = 500,
            MaxLevel = 10
        };

        var sources = new[]
        {
            new StatSource("equipment.sword", "attack", 20, 0.10, 30),
            new StatSource("skill.command", "attack", 10, 0.05, 20)
        };

        var snapshot = engine.Calculate(definition, 2, sources);

        Assert.Equal(159, snapshot.Attack);
        Assert.Equal(88, snapshot.Defense);
        Assert.Equal(550, snapshot.Health);
        Assert.Equal("1.0", snapshot.AlgorithmVersion);
    }

    [Fact]
    public void NegativeFinalStatsAreClampedToZero()
    {
        var engine = new StatCalculationEngine();
        var definition = new HeroDefinition
        {
            Id = "hero.zero",
            BaseAttack = 0,
            BaseDefense = 0,
            BaseHealth = 0,
            MaxLevel = 10
        };

        var snapshot = engine.Calculate(definition, 1, []);

        Assert.Equal(0, snapshot.Attack);
        Assert.Equal(0, snapshot.Defense);
        Assert.Equal(0, snapshot.Health);
    }
}
