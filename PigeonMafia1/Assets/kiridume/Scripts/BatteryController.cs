using UnityEngine;
using UnityEngine.UI;

// このスクリプトをアタッチしたオブジェクトにはCollider2Dが必須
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
    [SerializeField] Text getText;   // 頭上Canvas
    [SerializeField] private string HintText = "なにか落ちている"; //プレイヤーの頭上Text

    [Header("ユニークID")]
    public string objectId; //このオブジェクトの識別用ID

    [Header("メッセージUI")]
    [SerializeField] ItemGetMessageUI messageUI; //画面下のメッセージ

    void Awake()
    {
        // このオブジェクトのColliderをトリガーにする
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
    {
        // プレイヤーが範囲内にいなければ何もしない
        if (!K_PlayerOnTrigger) return;

        // すでに処理中なら何もしない（連打防止）
        if (isProcessing) return;
        // メッセージ表示中なら操作不可
        if (messageUI != null && messageUI.IsShowing()) return;

        // Eキーが押されたらバッテリー取得
        if (Input.GetKeyDown(KeyCode.E))
        {
            PickBattery();
        }
    }

    // バッテリー取得処理
    void PickBattery()
    {
        // プレイヤーまたはUIが未設定なら中断
        if (player == null || messageUI == null) return;

        // 処理中フラグON
        isProcessing = true;

        // トリガー状態を解除
        K_PlayerOnTrigger = false;

        // バッテリー回復
        player.RechargeBattery(K_rechargeAmount);

        // SE再生
        SEManager.Instance?.Play(SEType.BatteryGet, 0.2f);

        // 取得済みリストに登録（セーブ用）
        K_GameManager.Instance.destroyedObjectIds.Add(objectId);

        // 頭上UIを非表示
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

    // プレイヤーが入ったとき
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // プレイヤーtag以外は無視
        if (!collision.CompareTag("Player")) return;

        K_PlayerOnTrigger = true;
        // プレイヤーコンポーネント取得
        player = collision.GetComponent<PlayerController>();

        // 頭上テキスト更新
        if (getText != null)
            getText.text = HintText;

        // 頭上UI表示
        getTextCanvas?.SetActive(true);

        // 発見状態に変更
        ShowDiscovery();
    }

    // プレイヤーが出たとき
    private void OnTriggerExit2D(Collider2D collision)
    {
        // プレイヤーtag以外は無視
        if (!collision.CompareTag("Player")) return;

        K_PlayerOnTrigger = false;
        player = null;

        // 頭上UI非表示
        getTextCanvas?.SetActive(false);

        // 未発見状態に戻す
        HideDiscovery();
    }


    public void ShowDiscovery()
    {
        // 未発見UIを非表示
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        // 発見UIを表示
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
        // 未発見UIを表示
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        // 発見UIを表示
        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }
}
