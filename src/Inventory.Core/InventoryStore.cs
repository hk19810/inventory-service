using Newtonsoft.Json;

namespace Inventory.Core;

public class InventoryStore
{
    private const string Seed = """
        [
          { "Sku": "BOLT-M6", "Name": "M6 hex bolt", "Quantity": 1200, "Warehouse": "North" },
          { "Sku": "NUT-M6", "Name": "M6 nut", "Quantity": 950, "Warehouse": "North" },
          { "Sku": "WASH-M6", "Name": "M6 washer", "Quantity": 0, "Warehouse": "South" }
        ]
        """;

    private readonly Dictionary<string, StockItem> _items;

    public InventoryStore()
    {
        var items = JsonConvert.DeserializeObject<List<StockItem>>(Seed) ?? new List<StockItem>();
        _items = items.ToDictionary(item => item.Sku, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<StockItem> All() => _items.Values;

    public StockItem? Find(string sku) => _items.GetValueOrDefault(sku);
}
