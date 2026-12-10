namespace TradingEngine.MarketData;

public sealed record MarketDataSnapshot(
    string Symbol,
    DateTimeOffset Timestamp,
    decimal BestBid,
    decimal BestAsk,
    int BidQuantity,
    int AskQuantity
);

