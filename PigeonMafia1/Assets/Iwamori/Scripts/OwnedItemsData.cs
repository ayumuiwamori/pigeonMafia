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
            JsonUtility.FromJsonOverwrite(json, this);  // ✅ これでOK
        }
    }

    // セーブ処理
    public void Save()
    {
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