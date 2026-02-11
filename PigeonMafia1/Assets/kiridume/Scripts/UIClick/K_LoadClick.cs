using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class K_LoadClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のロード")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのロード")] GameObject click;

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
        Debug.Log("ロードが押されました");
        SEManager.Instance.Play(SEType.ButtonClick);

        Time.timeScale = 1f;   // これを追加

        // ① データ読み込み
        K_GameManager.Instance.Load();
        OwnedItemsData.Instance.Load();
        // ② シーン再読み込み
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
