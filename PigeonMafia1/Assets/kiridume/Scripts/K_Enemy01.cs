using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using DG.Tweening;
using UnityEngine.UI;

enum BattleState
{
    None,
    CutInPlaying,
    Talking,
    //WaitInput,
    Transitioning
}

[RequireComponent(typeof(Collider2D))]
public class K_Enemy01 : MonoBehaviour
{
    [Header("敵データ")]
    [SerializeField] EnemyBattleData enemyData;

    [Header("演出UI")]
    [SerializeField] GameObject battleCutInUI;
    [SerializeField] K_BattleCutInAnimation cutInAnim;
    [SerializeField] K_BattleRedFlash redFlash;
    [SerializeField] UIVisibliController uiController;
    [SerializeField] ItemGetMessageUI messageUI;

    [Header("接触時UI")]
    [SerializeField] GameObject undiscoveredUI;
    [SerializeField] GameObject discoveryUI;
    //[SerializeField] GameObject getTextCanvas;
    [SerializeField] Text text;
    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage;

    [Header("非表示にしたい")]
    [SerializeField] GameObject notesInfo;

    [Header("出現条件")]
    [SerializeField] Interect.ItemType requiredItem;

    [Header("この敵を消すアイテム（自分の報酬）")]
    [SerializeField] Interect.ItemType clearItem;

    [Header("表示制御用")]
    [SerializeField] GameObject enemyVisualRoot; // 見た目や当たり判定をまとめた親

    bool isPlayerInRange = false;

    //bool isUnlocked = false;

    BattleState state = BattleState.None;

    PlayerController player;

    GameObject spawnedEnemyImage;

    void Start()
    {
        /*// アイテム所持チェック追加
        if (OwnedItemsData.Instance != null &&
            OwnedItemsData.Instance.HasItem(requiredItem))
        {
            // アイテム所持しているなら削除
            Destroy(gameObject);
            return;
        }*/

        // すでに倒されているなら削除
        if (K_GameManager.Instance.defeatedEnemyIds.Contains(enemyData.enemyId))
        {
            Destroy(gameObject);
            return;
        }

        // 自分の落としたヒントアイテムをすでに所持していれば削除
        if (OwnedItemsData.Instance != null &&
        OwnedItemsData.Instance.HasItem(clearItem))
        {
            Destroy(gameObject);
            return;
        }

        // 出現条件のチェック
        UpdateSpawnState();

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

        if (OwnedItemsData.Instance == null)
            return;

        // 前の敵のアイテムを持っているか？
        bool hasRequiredItem = OwnedItemsData.Instance.HasItem(requiredItem);

        enemyVisualRoot.SetActive(hasRequiredItem);
    }

    void Awake()
    {
        // トリガー化
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Update()
    {

        if (!isPlayerInRange) return;

        if (state == BattleState.None && Input.GetKeyDown(KeyCode.E))
        {
            K_GameManager.Instance.SavePlayerPosition(transform);
            //ID
            K_GameManager.Instance.currentEnemyId = enemyData.enemyId;

            StartCoroutine(StartBattleCoroutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (text != null)
            text.text = displayMessage;

        isPlayerInRange = true;
        player = collision.GetComponent<PlayerController>();

        ShowDiscovery();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInRange = false;

        HideDiscovery();
    }

    IEnumerator StartBattleCoroutine()
    {
        state = BattleState.CutInPlaying;

        if (player != null)
        {
            // バッテリーの現在量を保存
            K_GameManager.Instance.savedBattery = player.GetCurrentBattery();
            K_GameManager.Instance.hasSavedBattery = true;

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

        messageUI.ShowMessage(enemyData.battleMessages, () =>
        {
            if (spawnedEnemyImage != null)
                Destroy(spawnedEnemyImage);

            StartCoroutine(LoadBattleScene());
        }, true);

        // 時間再開
        Time.timeScale = 1f;
    }

    IEnumerator LoadBattleScene()
    {
        state = BattleState.Transitioning;

        if (player != null)
            player.SetControlLock(true);

        Time.timeScale = 1f;
        SceneManager.LoadScene(enemyData.battleSceneName);
        yield break;
    }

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
