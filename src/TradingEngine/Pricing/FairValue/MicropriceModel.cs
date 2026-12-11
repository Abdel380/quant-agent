using TradingEngine.MarketData;

namespace TradingEngine.Pricing.FairValue;

public sealed class MicropriceModel : IFairValueModel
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

        if (market.BidQuantity <= 0 ||
            market.AskQuantity <= 0)
        {
            throw new ArgumentException(
                "Invalid market quantities.", nameof(market));
        }


        decimal totalQuantity =
            (decimal)market.BidQuantity + market.AskQuantity;
        // Weight prices by opposite-side quantities to account for order book imbalance.
        decimal microprice =
            (market.BestAsk * market.BidQuantity +
             market.BestBid * market.AskQuantity)
            / totalQuantity;

        return microprice;
    }
}
