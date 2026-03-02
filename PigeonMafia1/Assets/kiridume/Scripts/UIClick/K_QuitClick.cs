using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class K_QuitClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler,
     IPointerDownHandler,
     IPointerUpHandler
{
    [SerializeField, Header("通常状態のクイット")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのクイット")] GameObject click;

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
        Debug.Log("クイットが押されました");
        SEManager.Instance.Play(SEType.ButtonClick);

        //マップ内BGM停止
        if (K_BGMManager.Instance != null)
        {
            K_BGMManager.Instance.StopBGM();
        }

        SceneManager.LoadScene("Title");
    }
}
