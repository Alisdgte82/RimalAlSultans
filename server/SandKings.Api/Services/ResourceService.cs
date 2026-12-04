namespace SandKings.Api.Services;

public static class ResourceService
{
    public static bool TryApply(long gold, long food, long stone, long wood,
        long goldDelta, long foodDelta, long stoneDelta, long woodDelta,
        out long nextGold, out long nextFood, out long nextStone, out long nextWood)
    {
        nextGold = gold + goldDelta;
        nextFood = food + foodDelta;
        nextStone = stone + stoneDelta;
        nextWood = wood + woodDelta;

        return nextGold >= 0 && nextFood >= 0 && nextStone >= 0 && nextWood >= 0;
    }
}
