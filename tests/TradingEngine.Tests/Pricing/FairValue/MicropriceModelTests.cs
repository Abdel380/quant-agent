using TradingEngine.MarketData;
using TradingEngine.Pricing.FairValue;
using Xunit;

namespace TradingEngine.Tests.Pricing.FairValue;

public sealed class MicropriceModelTests
{
    private readonly MicropriceModel _model = new();

    [Theory]
    [InlineData(99.80, 100.20, 500, 500, 100.00)]
    [InlineData(99.80, 100.20, 900, 100, 100.16)]
    [InlineData(99.80, 100.20, 100, 900, 99.84)]
    [InlineData(99.80, 100.20, 700, 300, 100.08)]
    [InlineData(100.00, 100.00, 900, 100, 100.00)]
    [InlineData(60.00, 62.00, 300, 100, 61.50)]
    public void Calculate_ReturnsExpectedMicroprice(
        decimal bid,
        decimal ask,
        int bidQuantity,
        int askQuantity,
        decimal expected)
    {
        var market = CreateSnapshot(
            bid, ask, bidQuantity, askQuantity);

        decimal result = _model.Calculate(market);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-10.00, 100.00)]
    [InlineData(99.00, 0.00)]
    [InlineData(101.00, 100.00)]
    public void Calculate_ThrowsForInvalidPrices(
        decimal bid,
        decimal ask)
    {
        var market = CreateSnapshot(
            bid, ask, 500, 500);

        Assert.Throws<ArgumentException>(
            () => _model.Calculate(market));
    }

    [Theory]
    [InlineData(-100, 500)]
    [InlineData(500, -100)]
    [InlineData(0, 500)]
    [InlineData(500, 0)]
    [InlineData(0, 0)]
    public void Calculate_ThrowsForInvalidQuantities(
        int bidQuantity,
        int askQuantity)
    {
        var market = CreateSnapshot(
            99.80m, 100.20m,
            bidQuantity, askQuantity);

        Assert.Throws<ArgumentException>(
            () => _model.Calculate(market));
    }

    [Fact]
    public void Calculate_ThrowsForNullSnapshot()
    {
        Assert.Throws<ArgumentNullException>(
            () => _model.Calculate(null!));
    }

    private static MarketDataSnapshot CreateSnapshot(
        decimal bid,
        decimal ask,
        int bidQuantity,
        int askQuantity)
    {
        return new MarketDataSnapshot(
            Symbol: "TTE",
            Timestamp: DateTimeOffset.UnixEpoch,
            BestBid: bid,
            BestAsk: ask,
            BidQuantity: bidQuantity,
            AskQuantity: askQuantity
        );
    }
}
