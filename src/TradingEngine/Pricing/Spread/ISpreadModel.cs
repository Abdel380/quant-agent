using TradingEngine.MarketData;

namespace TradingEngine.Pricing.Spread;

public interface ISpreadModel
{
    decimal Calculate(
        decimal fairValue,
        MarketDataSnapshot market);
}
