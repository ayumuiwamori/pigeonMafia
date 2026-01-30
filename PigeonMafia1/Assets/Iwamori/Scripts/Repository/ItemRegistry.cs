using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// アイテム定義を ID から検索するためのレジストリ
/// ゲーム起動時に全 ItemDefinition をロードします
/// </summary>
public class ItemRegistry
{
    private static ItemRegistry instance;
    private Dictionary<string, ItemDefinition> itemsById = new Dictionary<string, ItemDefinition>();

    public static ItemRegistry Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ItemRegistry();
                instance.Initialize();
            }
            return instance;
        }
    }

    private void Initialize()
    {
        // Resources/Items フォルダから全ての ItemDefinition をロード
        ItemDefinition[] items = Resources.LoadAll<ItemDefinition>("Items");
        
        foreach (var item in items)
        {
            if (itemsById.ContainsKey(item.Id))
            {
                Debug.LogWarning($"[ItemRegistry] 重複したアイテムID: {item.Id}");
            }
            else
            {
                itemsById[item.Id] = item;
                Debug.Log($"[ItemRegistry] アイテム登録: {item.Id}");
            }
        }

        if (items.Length == 0)
        {
            Debug.LogWarning("[ItemRegistry] Resources/Items フォルダにアイテム定義が見つかりません");
        }
    }

    public ItemDefinition GetItem(string id)
    {
        if (itemsById.TryGetValue(id, out var item))
        {
            return item;
        }

        Debug.LogWarning($"[ItemRegistry] アイテムが見つかりません: {id}");
        return null;
    }

    public bool TryGetItem(string id, out ItemDefinition item)
    {
        return itemsById.TryGetValue(id, out item);
    }
}
