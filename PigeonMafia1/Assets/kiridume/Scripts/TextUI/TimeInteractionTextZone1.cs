using UnityEngine;
using UnityEngine.UI;
using System.Collections;


[RequireComponent(typeof(Collider2D))]
public class TimeInteractionTextZone : MonoBehaviour
{
    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage;

    [Header("プレイヤー頭上UI")]
    [SerializeField] GameObject textCanvas;
    [SerializeField] Text text;

    [Header("表示時間（秒）")]
    [SerializeField] float displayTime = 3f;

    Coroutine showCoroutine;

    void Awake()
    {
        // Trigger 前提
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (textCanvas != null)
            textCanvas.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (text != null)
            text.text = displayMessage;

        if (textCanvas != null)
            textCanvas.SetActive(true);

        // すでに動いていたら止める
        if (showCoroutine != null)
            StopCoroutine(showCoroutine);

        showCoroutine = StartCoroutine(HideAfterTime());
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (textCanvas != null)
            textCanvas.SetActive(false);
    }

    IEnumerator HideAfterTime()
    {
        yield return new WaitForSeconds(displayTime);

        if (textCanvas != null)
            textCanvas.SetActive(false);

        showCoroutine = null;
    }
}
