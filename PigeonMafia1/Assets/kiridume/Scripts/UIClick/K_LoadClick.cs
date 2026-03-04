using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class K_LoadClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler,
     IPointerDownHandler,
     IPointerUpHandler
{
    [SerializeField, Header("通常状態のロード")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのロード")] GameObject click;

    [SerializeField] Image targetImage;   // 色を変えたいImage
    [SerializeField] float darkAmount = 0.7f; // 暗さ（1が通常）

    Color originalColor;

    void Start()
    {
        nonClick.SetActive(true);
        click.SetActive(false);

        if (targetImage != null)
            originalColor = targetImage.color;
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

    // 押した瞬間に暗くする
    public void OnPointerDown(PointerEventData eventData)
    {
        if (targetImage != null)
        {
            targetImage.color = originalColor * darkAmount;
        }
    }

    // 離したら元に戻す
    public void OnPointerUp(PointerEventData eventData)
    {
        if (targetImage != null)
        {
            targetImage.color = originalColor;
        }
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

        /*// シーン再読み込み
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // データ読み込み
        K_GameManager.Instance.Load();
        OwnedItemsData.Instance.Load();*/

        if (K_GameManager.Instance != null)
        {
            K_GameManager.Instance.LoadGameFromTitle("yuanpeiyu");
        }
    }
}
