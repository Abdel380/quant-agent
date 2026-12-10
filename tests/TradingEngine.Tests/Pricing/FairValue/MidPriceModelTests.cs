using TradingEngine.MarketData;
using TradingEngine.Pricing.FairValue;
using Xunit;

namespace TradingEngine.Tests.Pricing.FairValue;

public sealed class MidPriceModelTests
{
    private readonly MidPriceModel _model = new();

    [Theory]
    [InlineData(99.80, 100.20, 100.00)]
    [InlineData(95.00, 105.00, 100.00)]
    [InlineData(100.00, 100.00, 100.00)]
    public void Calculate_ReturnsExpectedMidPrice(
        decimal bid,
        decimal ask,
        decimal expected)
    {
        var market = CreateSnapshot(bid, ask);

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
        var market = CreateSnapshot(bid, ask);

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
        decimal ask)
    {
        return new MarketDataSnapshot(
            Symbol: "TTE",
            Timestamp: DateTimeOffset.UnixEpoch,
            BestBid: bid,
            BestAsk: ask,
            BidQuantity: 500,
            AskQuantity: 500
        );
    }
}
