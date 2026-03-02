using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class K_QuitClick : MonoBehaviour,
     IPointerEnterHandler,
     IPointerExitHandler,
     IPointerClickHandler
{
    [SerializeField, Header("通常状態のクイット")] GameObject nonClick;
    [SerializeField, Header("マウスを重ねたときのクイット")] GameObject click;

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
