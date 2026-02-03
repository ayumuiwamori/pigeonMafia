using UnityEngine;

public class ItemHint : MonoBehaviour
{
    [Header("アイテムID（重複禁止）")]
    public string itemID; // 例: "Key_A", "Battery_01"

    public GameObject exclamationMark; // 感叹号对象

    public ItemGetON_UI_Test ItemGetON_UI_Test; // Inspectorでセット

    void Start()
    {
        // すでに取得済みなら最初から消す
        if (PlayerPrefs.GetInt(itemID, 0) == 1)
        {
            Destroy(gameObject);
            return;
        }

        if (exclamationMark != null)
            exclamationMark.SetActive(false);
    }

    public void Obtain()
    {
        // 取得済みとして保存
        PlayerPrefs.SetInt(itemID, 1);
        PlayerPrefs.Save();

        Debug.Log($"アイテム取得：{itemID}");
        if (ItemGetON_UI_Test != null)
        {
            ItemGetON_UI_Test.UpdateUI();
        }

        Destroy(gameObject);
    }

    public void ShowHint()
    {
        if (exclamationMark != null)
            exclamationMark.SetActive(true);
    }

    public void HideHint()
    {
        if (exclamationMark != null)
            exclamationMark.SetActive(false);
    }
}
