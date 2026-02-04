using UnityEngine;
using UnityEngine.UI;

public class ItemGetON_UI_Test : MonoBehaviour
{
    [Header("表示したいアイテムID")]
    public string itemID;   // 例: "Item_A"

    public GameObject itemGetONText;

    void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        bool hasItem = PlayerPrefs.GetInt(itemID, 0) == 1;
        itemGetONText.SetActive(hasItem);
    }
}
