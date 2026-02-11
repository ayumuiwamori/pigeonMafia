using UnityEngine;
using UnityEngine.EventSystems;

public class K_ExitClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のExit")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのExit")] GameObject click;
    [SerializeField, Header("クリックしたときに表示するもの")] GameObject info;   // Info（親）
    [SerializeField, Header("クリックしたときに表示するもの")] GameObject option;   // Option（親）
    [SerializeField, Header("クリックしたときに表示するもの(ノート)")] GameObject notes;
    [SerializeField, Header("クリックしたときに表示するもの(オプション)")] GameObject optionButton;
    [SerializeField, Header("クリックしたときに表示するもの(カラス)")] GameObject detection;

    [SerializeField] PlayerController player;

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
    }

    void Update()
    {
        if (gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInfo();
            return;
        }
        if (info.activeSelf && Input.GetKeyDown(KeyCode.Q))
        {
            CloseInfo();
        }
        if (option.activeSelf && Input.GetKeyDown(KeyCode.O))
        {
            CloseInfo();
        }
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
            CloseInfo();
        }
    }

    void CloseInfo()
    {
        K_NotesClick.isOpened = false;

        info.SetActive(false);    // Info非表示
        option.SetActive(false);    // Info非表示
        notes.SetActive(true); // Notesを表示
        optionButton.SetActive(true); // Optionボタンを表示
        detection.SetActive(true);//カラスを表示
        SEManager.Instance.Play(SEType.ButtonClick);
        Time.timeScale = 1f;      // ゲーム再開

        if (player != null)
            player.ForceUpdateInteractionUI();
    }

    void OnEnable()
    {
        nonClick.SetActive(true);
        click.SetActive(false);
    }
}
