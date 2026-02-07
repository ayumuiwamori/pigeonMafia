using UnityEngine;
using UnityEngine.EventSystems;

public class K_SeetClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] GameObject seet1;
    [SerializeField] GameObject seet2;

    [Header("Sheet2のときに表示したいUI")]
    [SerializeField] ItemGetON_UI_Test itemGetUI1;
    [SerializeField] ItemGetON_UI_Test itemGetUI2;
    [SerializeField] ItemGetON_UI_Test itemGetUI3;

    void Start()
    {
        seet1.SetActive(true);
        seet2.SetActive(false);
        SetItemUIActive(false);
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

            SetItemUIActive(true);
            UpdateAllItemUI();
        }
        else
        {
            seet1.SetActive(true);
            seet2.SetActive(false);

            PlaySE();

            SetItemUIActive(false);
        }
    }

    void SetItemUIActive(bool isActive)
    {
        if (itemGetUI1 != null) itemGetUI1.gameObject.SetActive(isActive);
        if (itemGetUI2 != null) itemGetUI2.gameObject.SetActive(isActive);
        if (itemGetUI3 != null) itemGetUI3.gameObject.SetActive(isActive);
    }

    void UpdateAllItemUI()
    {
        if (itemGetUI1 != null) itemGetUI1.UpdateUI();
        if (itemGetUI2 != null) itemGetUI2.UpdateUI();
        if (itemGetUI3 != null) itemGetUI3.UpdateUI();
    }

    void PlaySE()
    {
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.SheetOpen);
        }
    }
}
