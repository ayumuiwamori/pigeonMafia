using UnityEngine;
using UnityEngine.UI;

public class ItemGetON_UI_Test : MonoBehaviour
{
    [Header("アイテムタイプ")]
    public Interect.ItemType itemType;  // チェック対象のアイテムタイプ

    public GameObject itemGetONText;
    public GameObject itemGetONImage;

    void OnEnable()
    {
        if (OwnedItemsData.Instance != null)
        {
            UpdateUI();
        }
    }

    public void UpdateUI()
    {
        if (itemGetONText == null) return;
        if (itemGetONImage == null) return;

        if (OwnedItemsData.Instance != null)
        {
            // OwnedItemsDataから所持状況を取得
            bool hasItem = OwnedItemsData.Instance.HasItem(itemType);
            itemGetONText.SetActive(hasItem);
            itemGetONImage.SetActive(hasItem);
        }
    }
}
