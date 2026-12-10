using TradingEngine.MarketData;

namespace TradingEngine.Pricing.FairValue;

public interface IFairValueModel
{
    decimal Calculate(MarketDataSnapshot market);
}
