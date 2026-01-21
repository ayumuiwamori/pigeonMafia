using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// インベントリの実装（純粋なビジネスロジック）
/// MonoBehaviourには依存しない
/// </summary>
public class Inventory : IInventory
{
    private List<InventoryItem> items = new List<InventoryItem>();
    private IItemRepository repository;

    public Inventory(IItemRepository repository)
    {
        this.repository = repository;
    }

    public void AddItem(IItem item, int quantity = 1)
    {
        if (item == null)
        {
            Debug.LogError("AddItem: item が null です");
            return;
        }

        var existing = items.Find(x => x.Definition.Id == item.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            items.Add(new InventoryItem(item, quantity));
        }

        Debug.Log($"[Inventory] {item.DisplayName} x{quantity} を追加しました");
    }

    public void RemoveItem(IItem item, int quantity = 1)
    {
        if (item == null)
        {
            Debug.LogError("RemoveItem: item が null です");
            return;
        }

        var existing = items.Find(x => x.Definition.Id == item.Id);
        if (existing != null)
        {
            existing.Quantity -= quantity;
            if (existing.Quantity <= 0)
            {
                items.Remove(existing);
            }
            Debug.Log($"[Inventory] {item.DisplayName} x{quantity} を削除しました");
        }
    }

    public bool HasItem(IItem item, int quantity = 1)
    {
        if (item == null) return false;

        var existing = items.Find(x => x.Definition.Id == item.Id);
        return existing != null && existing.Quantity >= quantity;
    }

    public IReadOnlyList<InventoryItem> GetItems()
    {
        return items.AsReadOnly();
    }

    public void Save()
    {
        if (repository != null)
        {
            repository.Save(this);
        }
        else
        {
            Debug.LogWarning("[Inventory] repository が設定されていません");
        }
    }

    public void Load()
    {
        if (repository != null)
        {
            repository.Load(this);
        }
        else
        {
            Debug.LogWarning("[Inventory] repository が設定されていません");
        }
    }
}
