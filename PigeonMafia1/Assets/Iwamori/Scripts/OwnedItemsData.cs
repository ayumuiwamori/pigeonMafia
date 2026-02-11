using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class ItemData
{
    public Interect.ItemType Type;
    public int Number;
    public string Description;
}

[Serializable]
class SaveData
{
    public List<ItemData> items = new List<ItemData>();

    public string savedTime;
}

public class OwnedItemsData : MonoBehaviour
{
    public static OwnedItemsData Instance { get; private set; }

    // 所持アイテムリスト（public でシリアライズ対象に）
    public List<ItemData> OwnedItems = new List<ItemData>();

    //last saved time
    public string SavedTime;
    /*
    //初回かどうかの判断
    const string FirstPlayKey = "FirstPlay";*/

    const string SAVE_KEY = "ITEM_SAVE";

    void Awake()
    {/*
        if (Instance == null)
        {
            Instance = this;
            // ここでロード


            //アイテムのシーン間保持のため追加
            DontDestroyOnLoad(gameObject); // ★重要
            if (!PlayerPrefs.HasKey(FirstPlayKey))
            {
                // 初回起動
                OwnedItems.Clear();
                PlayerPrefs.SetInt(FirstPlayKey, 1);
                Save(); // 空データを保存
            }
            else
            {
                Load(); // 続きから
            }


        }
        else
        {
            Destroy(gameObject);
        }*/
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        /*
        bool hasSaveData = PlayerPrefs.HasKey("OwnedItems");

        if (!hasSaveData)
        {
            Debug.Log("新規データ開始");

            OwnedItems.Clear();
            Save(); // 空で保存
        }
        else
        {
            Debug.Log("セーブデータ読込");
            Load();
        }*/
    }
    /*
    // ロード処理（FromJsonOverwriteを使う）
    public void Load()
    {
        string json = PlayerPrefs.GetString("OwnedItems", "");
        if (!string.IsNullOrEmpty(json))
        {
            JsonUtility.FromJsonOverwrite(json, this);  // これでOK
        }
    }*/

    // セーブ処理
    public void Save()
    {/*
        SavedTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
        string json = JsonUtility.ToJson(this);
        PlayerPrefs.SetString("OwnedItems", json);
        PlayerPrefs.Save();*/


        SaveData data = new SaveData();



        //data.items = OwnedItems;
        // ★ リストをコピーする
        data.items = new List<ItemData>();
        foreach (var item in OwnedItems)
        {
            data.items.Add(new ItemData
            {
                Type = item.Type,
                Number = item.Number,
                Description = item.Description
            });
        }

        data.savedTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();

        SavedTime = data.savedTime;

        Debug.Log("セーブ完了: " + SavedTime);
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            Debug.Log("セーブデータがありません");
            return;
        }

        string json = PlayerPrefs.GetString(SAVE_KEY); Debug.Log("保存JSON: " + json);
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        /*
        OwnedItems = data.items ?? new List<ItemData>();
        SavedTime = data.savedTime;

        Debug.Log("ロード完了: " + SavedTime);


        // ★ ここ追加
        UpdateAllItemUI();
        Debug.Log("アイテム数: " + OwnedItems.Count);*/
        // ★ ここもコピー
        OwnedItems = new List<ItemData>();

        if (data.items != null)
        {
            foreach (var item in data.items)
            {
                OwnedItems.Add(new ItemData
                {
                    Type = item.Type,
                    Number = item.Number,
                    Description = item.Description
                });
            }
        }
        SavedTime = data.savedTime;

        UpdateAllItemUI();

        Debug.Log("ロード完了: " + SavedTime);
        Debug.Log("ロード後アイテム数: " + OwnedItems.Count);
    }

    public void Add(Interect.ItemType type, string description = "")
    {/*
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
        }*/
        // UI更新
        //UpdateAllItemUI();

        var item = OwnedItems.Find(x => x.Type == type);

        if (item == null)
        {
            item = new ItemData
            {
                Type = type,
                Number = 1,
                Description = description
            };
            OwnedItems.Add(item);
        }
        else
        {
            item.Number++;
        }
    }
    /*
    public bool HasItem(Interect.ItemType type)
    {
        return OwnedItems.Exists(x => x.Type == type);
    }*/

    // アイテムを減らす／削除する
    public void Remove(Interect.ItemType type, int count = 1)
    {/*
        var item = OwnedItems.Find(x => x.Type == type);
        if (item == null) return;

        item.Number -= count;
        if (item.Number <= 0)
        {
            OwnedItems.Remove(item);
        }

        // UI更新と自動保存
        //UpdateAllItemUI();
        Save();*/

        var item = OwnedItems.Find(x => x.Type == type);
        if (item == null) return;

        item.Number -= count;

        if (item.Number <= 0)
            OwnedItems.Remove(item);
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

    public void ResetData()
    {
        OwnedItems.Clear();
        SavedTime = "";
    }
}
/*
// アイテムデータ用のクラス（これも必要）
[System.Serializable]
public class ItemData
{
    public Interect.ItemType Type;
    public int Number;
    public string Description; // アイテムの説明テキスト
}*/