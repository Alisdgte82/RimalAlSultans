using SandKings.Api.Services;

namespace SandKings.Api.Tests;

public class ResourceServiceTests
{
    [Fact]
    public void PositiveDeltasIncreaseResources()
    {
        var applied = ResourceService.TryApply(500, 500, 250, 250, 100, 50, 25, 75,
            out var gold, out var food, out var stone, out var wood);

        Assert.True(applied);
        Assert.Equal(600, gold);
        Assert.Equal(550, food);
        Assert.Equal(275, stone);
        Assert.Equal(325, wood);
    }

    [Fact]
    public void NegativeBalanceIsRejected()
    {
        var applied = ResourceService.TryApply(100, 100, 100, 100, -101, -50, 0, 0,
            out var gold, out var food, out var stone, out var wood);

        Assert.False(applied);
        Assert.True(gold < 0);
        Assert.True(food >= 0);
    }
}