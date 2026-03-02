using UnityEngine;
using UnityEngine.EventSystems;

public class K_OptionClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のオプション")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのオプション")] GameObject click;
    [SerializeField, Header("クリックしたときに表示するもの")] GameObject option;   // Option（親）
    [SerializeField, Header("クリックしたときに表示消すもの(ノート)")] GameObject notes;
    [SerializeField, Header("クリックしたときに表示消すもの(カラス)")] GameObject detection;

    private bool isOpened = false;

    [SerializeField] PlayerController player;
    [SerializeField] ItemGetMessageUI messageUI;

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
        option.SetActive(false); // Infoは最初非表示
    }

    void Update()
    {
        // メッセージ中は開けない
        if (messageUI != null && messageUI.IsShowing()) return;

        // Oキーでノートを開く（常に）
        if (!isOpened && Input.GetKeyDown(KeyCode.O))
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
        K_NotesClick.isOpened = true;

        option.SetActive(true);        // Optionを表示
        gameObject.SetActive(false); // OptionButtonを非表示
        notes.SetActive(false); // Notesを非表示
        detection.SetActive(false);//カラスを非表示
        SEManager.Instance.Play(SEType.ButtonClick);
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
