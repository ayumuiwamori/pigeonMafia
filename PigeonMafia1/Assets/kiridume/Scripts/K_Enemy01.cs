using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using DG.Tweening;
using UnityEngine.UI;

// 戦闘の進行状態
enum BattleState
{
    None,            // 何もしていない状態
    CutInPlaying,    // カットイン演出中
    Talking,         // 会話中
    Transitioning    // シーン遷移中
}

// このスクリプトにはCollider2Dが必須
[RequireComponent(typeof(Collider2D))]

public class K_Enemy01 : MonoBehaviour
{
    [Header("敵データ")]
    [SerializeField] EnemyBattleData enemyData;// 敵の設定データ（画像・セリフ・遷移先など）

    [Header("演出UI")]
    [SerializeField] GameObject battleCutInUI;         // カットインUI全体
    [SerializeField] K_BattleCutInAnimation cutInAnim; // カットインアニメーション制御
    [SerializeField] K_BattleRedFlash redFlash;        // 赤点滅演出
    [SerializeField] UIVisibliController uiController; // 通常UIの表示制御
    [SerializeField] ItemGetMessageUI messageUI;       // メッセージ表示UI

    [Header("接触時UI")]
    [SerializeField] GameObject undiscoveredUI; // 未発見表示
    [SerializeField] GameObject discoveryUI;    // 発見表示
    [SerializeField] Text text;                 // 頭上テキスト

    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage; // プレイヤー接触時のテキスト

    [Header("非表示にしたい")]
    [SerializeField] GameObject notesInfo;

    [Header("出現条件")]
    [SerializeField] Interect.ItemType requiredItem; // 出現に必要なアイテム

    [Header("この敵を消すアイテム（自分の報酬）")]
    [SerializeField] Interect.ItemType clearItem;

    [Header("表示制御用")]
    [SerializeField] GameObject enemyVisualRoot; // 見た目や当たり判定

    bool isPlayerInRange = false; // プレイヤーが範囲内か

    BattleState state = BattleState.None; // 現在の戦闘状態

    PlayerController player; // プレイヤー参照

    GameObject spawnedEnemyImage; // 会話中に表示する敵画像

    void Start()
    {
        // 自分の落とすヒントアイテムをすでに所持していれば削除
        if (OwnedItemsData.Instance != null &&
        OwnedItemsData.Instance.HasItem(clearItem))
        {
            Destroy(gameObject);
            return;
        }

        // 出現条件のチェック
        UpdateSpawnState();

        // UI初期状態
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }

    void UpdateSpawnState()
    {
        if (OwnedItemsData.Instance == null)
            return;

        // 最初の敵は常に表示
        if (requiredItem == Interect.ItemType.None)
        {
            enemyVisualRoot.SetActive(true);
            return;
        }

        // 前の敵のアイテムを持っているか？
        bool hasRequiredItem = OwnedItemsData.Instance.HasItem(requiredItem);

        // 条件を満たしたら表示
        enemyVisualRoot.SetActive(hasRequiredItem);
    }

    void Awake()
    {
        // // Colliderをトリガーにする
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Update()
    {
        // プレイヤーが範囲外なら何もしない
        if (!isPlayerInRange) return;

        // 通常状態のときEキーを押すと → 戦闘開始
        if (state == BattleState.None && Input.GetKeyDown(KeyCode.E))
        {
            // プレイヤー位置保存（戦闘後戻る用）
            K_GameManager.Instance.SavePlayerPosition(transform);
            // 現在の敵IDを保存
            K_GameManager.Instance.currentEnemyId = enemyData.enemyId;

            // 戦闘開始コルーチン
            StartCoroutine(StartBattleCoroutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        // 頭上テキスト表示
        if (text != null)
            text.text = displayMessage;

        isPlayerInRange = true;
        // プレイヤー取得
        player = collision.GetComponent<PlayerController>();

        // 発見状態
        ShowDiscovery();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInRange = false;

        // 未発見状態
        HideDiscovery();
    }

    // 戦闘開始処理
    IEnumerator StartBattleCoroutine()
    {
        state = BattleState.CutInPlaying;

        if (player != null)
        {
            // バッテリーの現在量を保存
            K_GameManager.Instance.savedBattery = player.GetCurrentBattery();
            K_GameManager.Instance.hasSavedBattery = true;

            // プレイヤー操作ロック
            player.SetControlLock(true);
        }

        // 入力・移動停止（必要なら）
        Time.timeScale = 0f;

        // BGM停止
        if (K_BGMManager.Instance != null)
            K_BGMManager.Instance.StopBGM();

        // 足音などSE停止
        if (SEManager.Instance != null)
            SEManager.Instance.StopFootstep();

        // 演出UI表示
        if (battleCutInUI != null)
            battleCutInUI.SetActive(true);

        // 赤点滅開始
        if (redFlash != null)
            redFlash.Play();

        bool animationFinished = false;

        // 敵画像設定
        if (cutInAnim != null)
        {
            cutInAnim.SetEnemyImage(enemyData.cutInEnemyId);
        }

        // カットイン再生
        cutInAnim.Play(() =>
        {
            animationFinished = true;
        });

        // 演出終了待ち（TimeScale 0 でもOK）
        yield return new WaitUntil(() => animationFinished);

        // 赤点滅停止
        if (redFlash != null)
            redFlash.Stop();

        // 会話フェーズ

        // セリフ表示
        state = BattleState.Talking;

        uiController.HideGameplayUI(); // UIを隠す

        // 敵画像生成
        if (enemyData.enemyImagePrefab != null)
        {
            spawnedEnemyImage = Instantiate(
            enemyData.enemyImagePrefab,
            messageUI.transform
            );

            // TextBackGroundより後ろにする
            spawnedEnemyImage.transform.SetAsFirstSibling();

            RectTransform rect = spawnedEnemyImage.GetComponent<RectTransform>();
            rect.anchoredPosition = enemyData.imageAnchoredPosition;
            rect.localScale = enemyData.imageScale;
        }

        // メッセージ表示 → 終了後戦闘
        messageUI.ShowMessage(enemyData.battleMessages, () =>
        {
            if (spawnedEnemyImage != null)
                Destroy(spawnedEnemyImage);

            StartCoroutine(LoadBattleScene());
        }, true);

        // 時間再開
        Time.timeScale = 1f;
    }

    // 戦闘シーンへ遷移
    IEnumerator LoadBattleScene()
    {
        state = BattleState.Transitioning;

        if (player != null)
            player.SetControlLock(true);

        Time.timeScale = 1f;
        SceneManager.LoadScene(enemyData.battleSceneName);
        yield break;
    }

    // 発見状態
    void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);

        if (player != null)
            player.AddInteraction();

        // SE再生
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.Discovery, 0.3f);
        }
    }

    // 未発見状態
    void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);

        if (player != null)
        {
            player.RemoveInteraction();
        }


    }
}
