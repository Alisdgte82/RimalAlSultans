using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IStatCalculationEngine
{
    StatSnapshot Calculate(HeroDefinition definition, int level, IReadOnlyList<StatSource> sources);
}
