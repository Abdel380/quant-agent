namespace TradingEngine.Pricing.Inventory;

public interface IInventorySkewModel
{
    decimal Calculate(
        decimal fairValue,
        InventoryState inventory);
}
