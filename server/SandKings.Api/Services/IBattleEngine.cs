using SandKings.Api.Models;

namespace SandKings.Api.Services;

public interface IBattleEngine
{
    BattleResult Resolve(BattleSnapshot snapshot);
}
