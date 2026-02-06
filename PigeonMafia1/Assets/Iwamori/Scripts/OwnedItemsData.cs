using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class OwnedItemsData : MonoBehaviour
{
    public static OwnedItemsData Instance { get; private set; }

    // 所持アイテムリスト（public でシリアライズ対象に）
    public List<ItemData> OwnedItems = new List<ItemData>();

    //last saved time
    public string SavedTime;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // ここでロード
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ロード処理（FromJsonOverwriteを使う）
    public void Load()
    {
        string json = PlayerPrefs.GetString("OwnedItems", "");
        if (!string.IsNullOrEmpty(json))
        {
            JsonUtility.FromJsonOverwrite(json, this);  // これでOK
        }
    }

    // セーブ処理
    public void Save()
    {
        SavedTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        string json = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("OwnedItems", json);
        PlayerPrefs.Save();
    }

    public void Add(Interect.ItemType type, string description = "")
    {
        // ItemDataクラスが必要（後述）
        var item = OwnedItems.Find(x => x.Type == type);
        if (item == null)
        {
            item = new ItemData { Type = type, Number = 1, Description = description };
            OwnedItems.Add(item);
        }
        else
        {
            item.Number++;
            if (!string.IsNullOrEmpty(description))
            {
                item.Description = description;
            }
        }
        // UI更新
        UpdateAllItemUI();
    }

    // アイテムを減らす／削除する
    public void Remove(Interect.ItemType type, int count = 1)
    {
        var item = OwnedItems.Find(x => x.Type == type);
        if (item == null) return;

        item.Number -= count;
        if (item.Number <= 0)
        {
            OwnedItems.Remove(item);
        }

        // UI更新と自動保存
        UpdateAllItemUI();
        Save();
    }

    // アイテム所持状況をチェック
    public bool HasItem(Interect.ItemType type)
    {
        return OwnedItems.Find(x => x.Type == type) != null;
    }

    // アイテム数を取得
    public int GetItemCount(Interect.ItemType type)
    {
        var item = OwnedItems.Find(x => x.Type == type);
        return item != null ? item.Number : 0;
    }

    // すべてのItemGetON_UI_TestのUIを更新
    private void UpdateAllItemUI()
    {
        var uiControllers = FindObjectsByType<ItemGetON_UI_Test>(FindObjectsSortMode.None);
        foreach (var uiController in uiControllers)
        {
            uiController.UpdateUI();
        }
    }
}

// アイテムデータ用のクラス（これも必要）
[System.Serializable]
public class ItemData
{
    public Interect.ItemType Type;
    public int Number;
    public string Description; // アイテムの説明テキスト
}