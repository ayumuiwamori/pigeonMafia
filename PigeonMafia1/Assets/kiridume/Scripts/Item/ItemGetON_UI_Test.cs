using UnityEngine;
using UnityEngine.UI;

public class ItemGetON_UI_Test : MonoBehaviour
{
    [Header("ID")]
    public string itemID;   // ��: "Item_A"

    public GameObject itemGetONText;

    void OnEnable()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        
        if (itemGetONText == null) return;
        {
            bool hasItem = PlayerPrefs.GetInt(itemID, 0) == 1;
        itemGetONText.SetActive(hasItem);
        }
    }
}
