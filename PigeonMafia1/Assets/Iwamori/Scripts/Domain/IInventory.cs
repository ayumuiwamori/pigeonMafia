using System.Collections.Generic;

/// <summary>
/// インベントリの契約インターフェース
/// </summary>
public interface IInventory
{
    void AddItem(IItem item, int quantity = 1);
    void RemoveItem(IItem item, int quantity = 1);
    bool HasItem(IItem item, int quantity = 1);
    IReadOnlyList<InventoryItem> GetItems();
}
