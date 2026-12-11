using TradingEngine.MarketData;

namespace TradingEngine.Pricing.Spread;

public sealed class FixedSpreadModel : ISpreadModel
{
    private readonly decimal _spreadBps;

    public FixedSpreadModel(decimal spreadBps)
    {
        if (spreadBps <= 0 || spreadBps >= 20000m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(spreadBps),
                "Spread must be greater than 0 and below 20000 bps.");
        }

        _spreadBps = spreadBps;
    }

    public decimal Calculate(
        decimal fairValue,
        MarketDataSnapshot market)
    {
        ArgumentNullException.ThrowIfNull(market);

        if (fairValue <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fairValue),
                "Fair value must be positive.");
        }

        return fairValue * (_spreadBps / 10000m);
    }
}
