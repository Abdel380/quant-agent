using TradingEngine.Pricing.Inventory;
using Xunit;

namespace TradingEngine.Tests.Pricing.Inventory;

public sealed class InventorySkewModelTests
{
    private readonly InventorySkewModel _model = new(20m);

    [Theory]
    [InlineData(500, 0.00)]
    [InlineData(800, -0.06)]
    [InlineData(200, 0.06)]
    [InlineData(0, 0.10)]
    [InlineData(1000, -0.10)]
    [InlineData(1500, -0.20)]
    [InlineData(2000, -0.20)]
    public void Calculate_ReturnsExpectedSkew(
        int currentQuantity,
        decimal expected)
    {
        var inventory = new InventoryState(
            CurrentQuantity: currentQuantity,
            TargetQuantity: 500,
            MaxQuantity: 1000
        );

        decimal result = _model.Calculate(100m, inventory);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(50.00, -0.03)]
    [InlineData(100.00, -0.06)]
    [InlineData(500.00, -0.30)]
    public void Calculate_ScalesWithFairValue(
        decimal fairValue,
        decimal expected)
    {
        var inventory = new InventoryState(800, 500, 1000);

        decimal result = _model.Calculate(fairValue, inventory);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculate_ReturnsZeroWhenSkewIsDisabled()
    {
        var model = new InventorySkewModel(0m);
        var inventory = new InventoryState(800, 500, 1000);

        decimal result = model.Calculate(100m, inventory);

        Assert.Equal(0m, result);
    }

    [Theory]
    [InlineData(-20)]
    [InlineData(10000)]
    [InlineData(15000)]
    public void Constructor_ThrowsForInvalidMaxSkew(
        decimal maxSkewBps)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new InventorySkewModel(maxSkewBps));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Calculate_ThrowsForInvalidFairValue(
        decimal fairValue)
    {
        var inventory = new InventoryState(800, 500, 1000);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _model.Calculate(fairValue, inventory));
    }

    [Theory]
    [InlineData(-100, 500, 1000)]
    [InlineData(800, -100, 1000)]
    [InlineData(800, 1500, 1000)]
    [InlineData(800, 500, 0)]
    [InlineData(800, 500, -1000)]
    public void Calculate_ThrowsForInvalidInventory(
        int currentQuantity,
        int targetQuantity,
        int maxQuantity)
    {
        var inventory = new InventoryState(
            currentQuantity,
            targetQuantity,
            maxQuantity
        );

        Assert.Throws<ArgumentException>(
            () => _model.Calculate(100m, inventory));
    }

    [Fact]
    public void Calculate_ThrowsForNullInventory()
    {
        Assert.Throws<ArgumentNullException>(
            () => _model.Calculate(100m, null!));
    }
}
