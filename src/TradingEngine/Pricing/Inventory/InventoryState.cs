namespace TradingEngine.Pricing.Inventory;

public sealed record InventoryState(
    int CurrentQuantity,
    int TargetQuantity,
    int MaxQuantity
);
