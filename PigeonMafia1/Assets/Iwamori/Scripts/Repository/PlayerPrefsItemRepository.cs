using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// PlayerPrefs を使用したアイテム永続化実装
/// </summary>
public class PlayerPrefsItemRepository : IItemRepository
{
    private const string INVENTORY_KEY = "GameInventory";

    public void Save(Inventory inventory)
    {
        var items = inventory.GetItems();
        var wrapper = new InventoryWrapper();
        
        foreach (var item in items)
        {
            // ItemDefinition の ID と数量を保存
            wrapper.ItemIds.Add(item.Definition.Id);
            wrapper.Quantities.Add(item.Quantity);
        }

        string json = JsonUtility.ToJson(wrapper);
        PlayerPrefs.SetString(INVENTORY_KEY, json);
        PlayerPrefs.Save();

        Debug.Log($"[Repository] インベントリを保存しました: {json}");
    }

    public void Load(Inventory inventory)
    {
        string json = PlayerPrefs.GetString(INVENTORY_KEY, "");
        
        if (string.IsNullOrEmpty(json))
        {
            Debug.Log("[Repository] 保存されたインベントリデータがありません");
            return;
        }

        try
        {
            var wrapper = JsonUtility.FromJson<InventoryWrapper>(json);
            
            // アイテムを復元
            for (int i = 0; i < wrapper.ItemIds.Count; i++)
            {
                string itemId = wrapper.ItemIds[i];
                int quantity = wrapper.Quantities[i];
                
                // ここでアイテム定義を ID から取得する必要があります
                // 実装方法は後述
                Debug.Log($"[Repository] {itemId} x{quantity} を読み込みました");
            }

            Debug.Log("[Repository] インベントリを読み込みました");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[Repository] インベントリ読み込みエラー: {e.Message}");
        }
    }
}

/// <summary>
/// JSON シリアライズ用ラッパークラス
/// </summary>
[System.Serializable]
public class InventoryWrapper
{
    public List<string> ItemIds = new List<string>();
    public List<int> Quantities = new List<int>();
}
