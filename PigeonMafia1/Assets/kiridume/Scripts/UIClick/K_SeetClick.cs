using UnityEngine;
using UnityEngine.EventSystems;

public class K_SeetClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GameObject seet1;
    [SerializeField] GameObject seet2;

    [Header("Sheet2のときに表示したいUI")]
    [SerializeField] ItemGetON_UI_Test itemGetUI;

    void Start()
    {
        seet1.SetActive(true);
        seet2.SetActive(false);

        if (itemGetUI != null)
            itemGetUI.gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 左クリックのみ
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        // ページ切り替え
        if (seet1.activeSelf)
        {
            seet1.SetActive(false);
            seet2.SetActive(true);

            PlaySE();

            if (itemGetUI != null)
            {
                itemGetUI.gameObject.SetActive(true);
                itemGetUI.UpdateUI(); // ItemGetON_UI_Test.cs
            }
        }
        else
        {
            seet1.SetActive(true);
            seet2.SetActive(false);

            PlaySE();

            if (itemGetUI != null)
                itemGetUI.gameObject.SetActive(false);
        }
    }

    void PlaySE()
    {
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.SheetOpen);
        }
    }
}
