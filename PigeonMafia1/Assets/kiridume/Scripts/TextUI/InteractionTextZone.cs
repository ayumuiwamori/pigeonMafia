using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(Collider2D))]
public class InteractionTextZone : MonoBehaviour
{
    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage;

    [Header("プレイヤー頭上UI")]
    [SerializeField] GameObject textCanvas;
    [SerializeField] Text text;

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
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (textCanvas != null)
            textCanvas.SetActive(false);
    }
}
