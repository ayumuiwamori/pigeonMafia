using UnityEngine;

public class ItemHint : MonoBehaviour
{
    [Header("アイテムID（重複禁止）")]
    public string itemID; // 例: "Key_A", "Battery_01"

    [Header("Detection UI（Canvas内）")]
    public GameObject undiscoveredUI;
    public GameObject discoveryUI;

    public ItemGetON_UI_Test itemGetUI; // 取得時UI

    void Start()
    {
        // すでに取得済みなら最初から消す
        if (PlayerPrefs.GetInt(itemID, 0) == 1)
        {
            Destroy(gameObject);
            return;
        }

        // 初期状態
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }

    public void Obtain()
    {
        // 取得済みとして保存
        PlayerPrefs.SetInt(itemID, 1);
        PlayerPrefs.Save();

        Debug.Log($"アイテム取得：{itemID}");

        if (itemGetUI != null)
            itemGetUI.UpdateUI();

        Destroy(gameObject);
    }

    // ▶ プレイヤーが近づいた
    public void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);
    }

    // ▶ 離れた
    public void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }
}
