using UnityEngine;

[RequireComponent(typeof(Collider2D))]

[System.Serializable]
public class NPCImageChange
{
    public int messageIndex;     // 何番目のメッセージで
    public GameObject image;     // どの画像を表示するか
}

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

    [Header("会話中の画像切り替え設定")]
    [SerializeField] NPCImageChange[] imageChanges;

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

        // 会話中はここで画像更新
        if (isMessageShowing && messageUI != null)
        {
            UpdateNPCImage();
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
            HideAllNPCImages();

            if (player != null)
                player.SetControlLock(false);

            isMessageShowing = false;

            inputBlockTimer = 0.2f;   // 0.2秒だけ受付しない

            if (isPlayerInside && textCanvas != null)
                textCanvas.SetActive(true);
        });
    }

    void UpdateNPCImage()
    {
        if (imageChanges == null || imageChanges.Length == 0) return;

        int current = messageUI.GetCurrentIndex();

        foreach (var change in imageChanges)
        {
            if (change.messageIndex == current)
            {
                HideAllNPCImages();   // 先に全部消す

                // 該当画像だけ表示
                if (change.image != null)
                    change.image.SetActive(true);

                break;
            }
        }
    }

    void HideAllNPCImages()
    {
        if (imageChanges == null) return;

        foreach (var c in imageChanges)
        {
            if (c.image != null)
                c.image.SetActive(false);
        }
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
