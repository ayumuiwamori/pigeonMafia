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
    [SerializeField] GameObject getTextCanvas;
    [SerializeField] Text text;
    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage;

    [Header("非表示にしたい")]
    [SerializeField] GameObject notesInfo;

    [Header("出現条件")]
    [SerializeField] Interect.ItemType requiredItem;
    [SerializeField] bool requireItem = false;

    bool isPlayerInRange = false;

    bool isUnlocked = false;

    BattleState state = BattleState.None;

    PlayerController player;

    GameObject spawnedEnemyImage;

    void Start()
    {
        // アイテム所持チェック
        if (requireItem)
        {
            /*if (!OwnedItemsData.Instance.HasItem(requiredItem))
            {
                Destroy(gameObject);
                return;
            }*/
        }

        // すでに倒されているなら削除
        if (K_GameManager.Instance.defeatedEnemyIds.Contains(enemyData.enemyId))
        {
            Destroy(gameObject);
            return;
        }

        CheckSpawnCondition();

        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
        /*
        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);*/
    }

    void Awake()
    {
        // トリガー化
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void Update()
    {
        /*if (K_NotesClick.isOpened)
        {
            getTextCanvas.SetActive(false);
            return;
        }

        if (isPlayerInRange)
            getTextCanvas.SetActive(true);
        else
            getTextCanvas.SetActive(false);

        if (isPlayerInRange && state == BattleState.None && Input.GetKeyDown(KeyCode.E))
        {
            K_GameManager.Instance.SavePlayerPosition(transform);
            K_GameManager.Instance.currentEnemyId = enemyData.enemyId;
            StartCoroutine(StartBattleCoroutine());
        }*/

        CheckSpawnCondition();

        if (!isPlayerInRange) return;

        if (state == BattleState.None && Input.GetKeyDown(KeyCode.E))
        {
            K_GameManager.Instance.SavePlayerPosition(transform);
            //ID
            K_GameManager.Instance.currentEnemyId = enemyData.enemyId;

            StartCoroutine(StartBattleCoroutine());
        }
    }

    void CheckSpawnCondition()
    {
        if (!requireItem)
        {
            gameObject.SetActive(true);
            return;
        }

        bool hasItem = OwnedItemsData.Instance.HasItem(requiredItem);

        if (hasItem)
        {
            if (!isUnlocked)
            {
                gameObject.SetActive(true);
                isUnlocked = true;
            }
        }
        else
        {
            gameObject.SetActive(false);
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
            player.SetControlLock(true);

        //isTransitioning = true;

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

        // 敵画像を表示
        /*if (enemyImageUI != null)
            enemyImageUI.SetActive(true);*/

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

        /*messageUI.ShowMessage(enemyMessage, () =>
        {
            // メッセージ終了 → 敵画像を消す
            if (enemyImageUI != null)
                enemyImageUI.SetActive(false);

            StartCoroutine(LoadBattleScene());
        });*/

        messageUI.ShowMessage(enemyData.battleMessages, () =>
        {
            if (spawnedEnemyImage != null)
                Destroy(spawnedEnemyImage);

            StartCoroutine(LoadBattleScene());
        }, true);

        // 時間再開
        Time.timeScale = 1f;
        /*
        // ここを追加
        waitKeyRelease = true;

        // 入力待ち状態へ
        state = BattleState.WaitInput;*/
    }

    IEnumerator LoadBattleScene()
    {
        state = BattleState.Transitioning;

        if (player != null)
            player.SetControlLock(true);

        Time.timeScale = 1f;
        //SceneManager.LoadScene(nextSceneName);
        SceneManager.LoadScene(enemyData.battleSceneName);
        yield break;
    }

    void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);
        /*
        if (getTextCanvas != null)
        {
            getTextCanvas.SetActive(true);
        }*/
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
        /*
        if (getTextCanvas != null)
        {
            getTextCanvas.SetActive(false);
        }*/
        if (player != null)
        {
            player.RemoveInteraction();
        }


    }
}
