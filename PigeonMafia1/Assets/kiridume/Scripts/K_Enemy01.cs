using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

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
    [Header("遷移シーン")]
    [SerializeField] string nextSceneName = "Level1Scene";

    [Header("演出UI")]
    [SerializeField] GameObject battleCutInUI; // 敵画像など
    [SerializeField] K_BattleCutInAnimation cutInAnim;

    [SerializeField] K_BattleRedFlash redFlash;

    bool isPlayerInRange = false;
    //bool isTransitioning = false;

    [SerializeField] ItemGetMessageUI messageUI;
    [SerializeField, TextArea]
    string enemyMessage = "くそったれの侵入者、戦う覚悟はできているのか！！";

    BattleState state = BattleState.None;

    PlayerController player;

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
            StartCoroutine(StartBattleCoroutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInRange = true;
        player = collision.GetComponent<PlayerController>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPlayerInRange = false;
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

        messageUI.ShowMessage(enemyMessage, () =>
        {
            StartCoroutine(LoadBattleScene());
        });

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
        SceneManager.LoadScene(nextSceneName);
        yield break;
    }
}
