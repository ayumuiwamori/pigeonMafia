using UnityEngine;
using UnityEngine.EventSystems;

public class K_SaveClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のセーブ")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのセーブ")] GameObject click;

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
    }

    // マウスが乗った
    public void OnPointerEnter(PointerEventData eventData)
    {
        nonClick.SetActive(false);
        click.SetActive(true);
        SEManager.Instance.Play(SEType.MouseOverlap);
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
        Debug.Log("セーブが押されました");
        SEManager.Instance.Play(SEType.ButtonClick);

        // ★ これを追加
        K_GameManager.Instance.Save();

        OwnedItemsData.Instance.Save();

        string last = OwnedItemsData.Instance?.SavedTime ?? "保存日時なし";
        Debug.Log($"保存を実行しました: {last}");


    }
}
