using UnityEngine;
using UnityEngine.EventSystems;

public class K_OptionClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のノート")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのノート")] GameObject click;
    [SerializeField, Header("クリックしたときに表示するもの")] GameObject info;   // Info（親）

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
        info.SetActive(false); // Infoは最初非表示
    }

    // マウスが乗った
    public void OnPointerEnter(PointerEventData eventData)
    {
        nonClick.SetActive(false);
        click.SetActive(true);
    }

    // マウスが離れた
    public void OnPointerExit(PointerEventData eventData)
    {
        nonClick.SetActive(true);
        click.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // 左クリックのみ反応
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OpenInfo();
        }
    }

    void OpenInfo()
    {
        info.SetActive(true);        // Infoを表示
        Time.timeScale = 0f;         // ゲーム停止
    }
}
