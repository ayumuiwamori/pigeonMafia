using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PressEMessageZone : MonoBehaviour
{
    [Header("頭上UI")]
    [SerializeField] GameObject textCanvas;
    [SerializeField] UnityEngine.UI.Text text;
    [SerializeField] string hintMessage = "？";

    [Header("接触時UI")]
    [SerializeField] GameObject undiscoveredUI;
    [SerializeField] GameObject discoveryUI;

    [Header("表示するメッセージ")]
    [TextArea]
    [SerializeField] string[] message;

    [Header("参照")]
    [SerializeField] ItemGetMessageUI messageUI;

    [SerializeField] PlayerController player;
    bool isPlayerInside = false;
    bool isMessageShowing = false;

    float inputBlockTimer = 0f;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        if (textCanvas != null)
            textCanvas.SetActive(false);

        player = FindFirstObjectByType<PlayerController>();
    }

    void Update()
    {
        //追加
        if (inputBlockTimer > 0f)
        {
            inputBlockTimer -= Time.deltaTime;
            return;
        }

        if (!isPlayerInside) return;

        // メッセージ表示中は受付しない
        if (isMessageShowing) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            ShowMessage();
        }
    }

    void ShowMessage()
    {
        isMessageShowing = true;

        // プレイヤー操作ロック
        if (player != null)
            player.SetControlLock(true);

        if (textCanvas != null)
            textCanvas.SetActive(false);

        messageUI.ShowMessage(message, () =>
        {
            // メッセージ終了時に操作解除
            if (player != null)
                player.SetControlLock(false);

            isMessageShowing = false;

            inputBlockTimer = 0.2f;   // ← 追加（0.2秒だけ受付しない）

            if (isPlayerInside && textCanvas != null)
                textCanvas.SetActive(true);
        });
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInside = true;

        if (text != null)
            text.text = hintMessage;

        if (textCanvas != null)
            textCanvas.SetActive(true);
        ShowDiscovery();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInside = false;

        if (textCanvas != null)
            textCanvas.SetActive(false);
        HideDiscovery();
    }

    void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);

        // SE再生
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.Discovery, 0.3f);
        }
    }

    void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }
}
