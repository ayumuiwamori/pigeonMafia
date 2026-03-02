using UnityEngine;
using UnityEngine.EventSystems;

public class K_NotesClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のノート")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのノート")] GameObject click;
    [SerializeField, Header("クリックしたときに表示するもの")] GameObject info;   // Info（親）
    [SerializeField, Header("クリックしたときに表示消すもの(オプションボタン)")] GameObject option;
    [SerializeField, Header("クリックしたときに表示消すもの(カラス)")] GameObject detection;

    public static bool isOpened = false;

    [SerializeField] PlayerController player;
    [SerializeField] ItemGetMessageUI messageUI;

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
        info.SetActive(false); // Infoは最初非表示
    }

    void Update()
    {
        // メッセージ中は開けない
        if (messageUI != null && messageUI.IsShowing()) return;

        // Qキーでノートを開く（常に）
        if (!isOpened && Input.GetKeyDown(KeyCode.Q))
        {
            OpenInfo();
        }
    }

    // マウスが乗った
    public void OnPointerEnter(PointerEventData eventData)
    {
        // メッセージ中は反応させない
        if (messageUI != null && messageUI.IsShowing()) return;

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
        // メッセージ中は開けない
        if (messageUI != null && messageUI.IsShowing()) return;

        // 左クリックのみ反応
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OpenInfo();
        }
    }

    void OpenInfo()
    {
        isOpened = true;

        info.SetActive(true);        // Infoを表示
        gameObject.SetActive(false); // Notesを非表示
        option.SetActive(false); // Optionを非表示
        detection.SetActive(false);//カラスを非表示
        SEManager.Instance.Play(SEType.SheetOpen);
        Time.timeScale = 0f;         // ゲーム停止

        if (player != null)
            player.ForceUpdateInteractionUI();
    }

    void OnEnable()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
    }
}
