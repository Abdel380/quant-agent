using TradingEngine.MarketData;

namespace TradingEngine.Pricing.FairValue;

public sealed class MidPriceModel : IFairValueModel
{
    public decimal Calculate(MarketDataSnapshot market)
    {
        ArgumentNullException.ThrowIfNull(market);

        if (market.BestBid <= 0 ||
            market.BestAsk <= 0 ||
            market.BestBid > market.BestAsk)
        {
            throw new ArgumentException(
                "Invalid market prices.", nameof(market));
        }

        return (market.BestBid + market.BestAsk) / 2m;
    }
}
