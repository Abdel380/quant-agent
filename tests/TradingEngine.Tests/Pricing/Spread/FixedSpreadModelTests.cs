using TradingEngine.MarketData;
using TradingEngine.Pricing.Spread;
using Xunit;

namespace TradingEngine.Tests.Pricing.Spread;

public sealed class FixedSpreadModelTests
{
    [Theory]
    [InlineData(100.00, 40, 0.40)]
    [InlineData(50.00, 40, 0.20)]
    [InlineData(500.00, 40, 2.00)]
    [InlineData(100.00, 20, 0.20)]
    [InlineData(100.00, 100, 1.00)]
    [InlineData(100.16, 40, 0.40064)]
    public void Calculate_ReturnsExpectedSpread(
        decimal fairValue,
        decimal spreadBps,
        decimal expected)
    {
        var model = new FixedSpreadModel(spreadBps);
        var market = CreateSnapshot();

        decimal result = model.Calculate(fairValue, market);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-40)]
    [InlineData(0)]
    [InlineData(20000)]
    [InlineData(25000)]
    public void Constructor_ThrowsForInvalidSpread(
        decimal spreadBps)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new FixedSpreadModel(spreadBps));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Calculate_ThrowsForInvalidFairValue(
        decimal fairValue)
    {
        var model = new FixedSpreadModel(40m);
        var market = CreateSnapshot();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => model.Calculate(fairValue, market));
    }

    [Fact]
    public void Calculate_ThrowsForNullSnapshot()
    {
        var model = new FixedSpreadModel(40m);

        Assert.Throws<ArgumentNullException>(
            () => model.Calculate(100m, null!));
    }

    private static MarketDataSnapshot CreateSnapshot()
    {
        return new MarketDataSnapshot(
            Symbol: "TTE",
            Timestamp: DateTimeOffset.UnixEpoch,
            BestBid: 99.80m,
            BestAsk: 100.20m,
            BidQuantity: 500,
            AskQuantity: 500
        );
    }
}
