namespace TradingEngine.Pricing.Inventory;

public sealed class InventorySkewModel : IInventorySkewModel
{
    private readonly decimal _maxSkewBps;

    public InventorySkewModel(decimal maxSkewBps)
    {
        if (maxSkewBps < 0 || maxSkewBps >= 10000m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxSkewBps),
                "Max skew must be between 0 and 10000 bps."); // The PricingEngine will cap the final skew at half the spread.
        }

        _maxSkewBps = maxSkewBps;
    }

    public decimal Calculate(
        decimal fairValue,
        InventoryState inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);

        if (fairValue <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fairValue),
                "Fair value must be positive.");
        }

        if (inventory.MaxQuantity <= 0 ||
            inventory.CurrentQuantity < 0 ||
            inventory.TargetQuantity < 0 ||
            inventory.TargetQuantity > inventory.MaxQuantity)
        {
            throw new ArgumentException(
                "Invalid inventory parameters.", nameof(inventory));
        }

        // Measure the inventory imbalance relative to the target.
        decimal inventoryRatio =
            ((decimal)inventory.CurrentQuantity -
             inventory.TargetQuantity)
            / inventory.MaxQuantity;

        // Cap the imbalance to prevent excessive adjustments.
        inventoryRatio = Math.Clamp(inventoryRatio, -1m, 1m);

        // Convert the maximum skew from basis points to a price adjustment.
        decimal maxSkew =
            fairValue * (_maxSkewBps / 10000m);

        
        return -inventoryRatio * maxSkew;
    }
}
