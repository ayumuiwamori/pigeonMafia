using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]

public class BatteryController : MonoBehaviour
{
    public float K_rechargeAmount = 30f; //バッテリー回復量

    private bool K_PlayerOnTrigger = false; //プレイヤーがトリガー内にいるか
    private PlayerController player; //プレイヤー参照
    private bool isProcessing = false; // ← 追加（多重防止）

    [Header("Detection UI（Canvas内）")]
    public GameObject undiscoveredUI; //見つかっていないとき用UI参照
    public GameObject discoveryUI; //見つかっているとき用UI参照

    [Header("Player側UI")]
    public GameObject getTextCanvas; // Playerの頭上UI
    [SerializeField] Text getText;   // Canvas内のText
    [SerializeField] private string HintText = "なにか落ちている"; //プレイヤーの頭上Text

    [Header("ユニークID")]
    public string objectId; //セーブ用のユニークID

    [Header("メッセージUI")]
    [SerializeField] ItemGetMessageUI messageUI; //画面下のメッセージ

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        // すでにバッテリー取得済みなら即削除
        if (K_GameManager.Instance.destroyedObjectIds.Contains(objectId))
        {
            Destroy(gameObject);
        }
        // 未発見UI表示
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);
        // 発見UI非表示
        if (discoveryUI != null)
            discoveryUI.SetActive(false);
        // 頭上UI非表示
        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
    }

    void Update()
    {/*
        if (K_PlayerOnTrigger && Input.GetKeyDown(KeyCode.E)) //プレイヤーが範囲内にいるときにEキーを押したら
        {
            if (player != null && messageUI != null) //プレイヤーとメッセージのUIが存在しているなら
            {
                K_PlayerOnTrigger = false; //プレイヤーのトリガー範囲をリセット

                player.SetControlLock(true); //プレイヤーの操作をロック

                player.RechargeBattery(K_rechargeAmount); //バッテリー回復

                SEManager.Instance.Play(SEType.BatteryGet, 0.2f); //取得SE再生

                K_GameManager.Instance.destroyedObjectIds.Add(objectId); //取得済みIDとして登録

                // メッセージ表示
                messageUI.ShowMessage(
            new string[] { "バッテリーを拾いました" },
            () =>
            {
                player.SetControlLock(false); //メッセージ終了後にプレイヤーの操作を解放
                Destroy(gameObject); //オブジェクト削除
            }
        );
            }
        }*/

        if (!K_PlayerOnTrigger) return;

        if (isProcessing) return; // ← 追加
        if (messageUI != null && messageUI.IsShowing()) return; // ← 追加

        if (Input.GetKeyDown(KeyCode.E))
        {
            PickBattery();
        }
    }

    void PickBattery()
    {
        if (player == null || messageUI == null) return;

        isProcessing = true; // ← 追加

        K_PlayerOnTrigger = false;

        // バッテリー回復
        player.RechargeBattery(K_rechargeAmount);

        // SE再生
        SEManager.Instance?.Play(SEType.BatteryGet, 0.2f);

        // 取得済み登録
        K_GameManager.Instance.destroyedObjectIds.Add(objectId);

        getTextCanvas?.SetActive(false);

        // メッセージ表示（操作ロックなし）
        messageUI.ShowMessage(
            new string[] { "バッテリーを拾いました" },
            () =>
            {
                Destroy(gameObject);
            }
        );
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {/*
        // プレイヤーにPlayerタグがついているか確認
        if (collision.CompareTag("Player"))
        {
            K_PlayerOnTrigger = true;
            player = collision.GetComponent<PlayerController>();// PlayerControllerスクリプト参照
            // 頭上Textを設定
            if (getText != null)
                getText.text = TextString;
        }

        ShowDiscovery();// 発見時UI表示
        // 頭上UI表示
        if (getTextCanvas != null)
            getTextCanvas.SetActive(true);
        if (!collision.CompareTag("Player")) return; // プレイヤー以外なら終了

        player = collision.GetComponent<PlayerController>(); // PlayerControllerスクリプト参照

        if (getText != null)
            getText.text = TextString;

        ShowDiscovery();*/

        if (!collision.CompareTag("Player")) return;

        K_PlayerOnTrigger = true;
        player = collision.GetComponent<PlayerController>();

        if (getText != null)
            getText.text = HintText;

        getTextCanvas?.SetActive(true);

        ShowDiscovery();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {/*
        if (collision.CompareTag("Player"))
        {
            K_PlayerOnTrigger = false;
            player = null;
        }

        HideDiscovery();

        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
        if (!collision.CompareTag("Player")) return;

        player = null;

        HideDiscovery();*/

        if (!collision.CompareTag("Player")) return;

        K_PlayerOnTrigger = false;
        player = null;

        getTextCanvas?.SetActive(false);

        HideDiscovery();
    }


    public void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);
        // SE再生
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.Discovery, 0.2f);
        }
    }

    // 離れた
    public void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }
}
