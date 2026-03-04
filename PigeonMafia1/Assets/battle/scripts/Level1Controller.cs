using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class Level1Controller : MonoBehaviour
{
    [Header("UI Text")]
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI enemyScoreText;
    public TextMeshProUGUI timeText;

    [Header("UI Images")]
    public Image winImage;          // 胜利图片
    public Image loseImage;         // 失败图片

    [Header("UI Buttons")]
    public GameObject restartButton;

    [Header("Game Settings")]
    public int enemyScorePerSecond = 1;  // 加算量
    public float enemyScoreIntervalMin = 0.5f;   // 最小間隔
    public float enemyScoreIntervalMax = 1.5f;   // 最大間隔

    public float gameTime = 10f;         // 1ゲームの時間
    private float nextEnemyInterval = 1f;        // 次の加点までの時間

    [Header("Audio")]
    public AudioSource bgmSource;        // 背景音乐

    [Header("SE")]
    [SerializeField] AudioSource seSource;   // 効果音用
    [SerializeField] AudioClip winSE;        // 勝利SE
    [SerializeField] AudioClip loseSE;

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    [Header("Battle Slider")]
    public BattleSliderController battleSliderController;

    [Header("Time Slider")]
    [SerializeField] private Slider timeSlider;

    [Header("Battle Scene")]
    public string NextScene = "lv1";

    private int playerScore = 0;
    private int enemyScore = 0;
    private float timer;
    private bool isGameOver = false;

    private bool isWaitingForInput = false;
    private bool finalIsWin = false;

    // 敵用タイマー
    private float enemyTimer = 0f;

    void Start()
    {
        timer = gameTime;

        if (timeSlider != null)
        {
            timeSlider.maxValue = 1f;
            timeSlider.value = 1f;
        }

        // 初始化 UI
        playerScoreText.text = "Player: 0";
        enemyScoreText.text = "Enemy: 0";
        timeText.text = "Time: " + Mathf.Ceil(timer);

        restartButton.SetActive(false);
        winImage.gameObject.SetActive(false);
        loseImage.gameObject.SetActive(false);

        // 播放 BGM
        if (bgmSource != null)
            bgmSource.Play();

        // 最初の加点間隔をランダムで決める
        nextEnemyInterval = Random.Range(enemyScoreIntervalMin, enemyScoreIntervalMax);
    }

    void Update()
    {
        // 勝利時のみクリック受付
        if (isWaitingForInput && finalIsWin)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                ReturnToMap();
            }
        }

        if (isGameOver) return;

        // 制限時間
        timer -= Time.deltaTime;
        timeText.text = "" + Mathf.Ceil(timer);

        if (timer <= 0)
        {
            EndGame();
        }

        if (timeSlider != null)
        {
            timeSlider.value = timer / gameTime;
        }

        // 敵加点処理（ランダム間隔）
        enemyTimer += Time.deltaTime;
        if (enemyTimer >= nextEnemyInterval)
        {
            enemyScore += enemyScorePerSecond;
            UpdateUI();

            // ここでスライダーに反映
            if (battleSliderController != null)
                battleSliderController.SetEnemyScore(enemyScore);

            // 次の加点までの間隔をランダムに設定
            nextEnemyInterval = Random.Range(enemyScoreIntervalMin, enemyScoreIntervalMax);
            enemyTimer = 0f;
        }

        // プレイヤー加算
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PlayerAddScore();

            // ここでスライダーに反映
            if (battleSliderController != null)
                battleSliderController.SetPlayerScore(playerScore);
        }
    }
    /*
    void EnemyAddScore()
    {
        if (isGameOver) return;
        enemyScore += enemyScorePerSecond;
        UpdateUI();
    }*/

    public void PlayerAddScore()
    {
        if (isGameOver) return;
        playerScore += 1;
        UpdateUI();
    }

    void EndGame()
    {
        isGameOver = true;

        CancelInvoke();

        finalIsWin = playerScore > enemyScore;

        if (finalIsWin)
        {
            winImage.gameObject.SetActive(true);
            loseImage.gameObject.SetActive(false);
            restartButton.SetActive(false);

            if (seSource != null && winSE != null)
                seSource.PlayOneShot(winSE);

            // 勝利時だけクリック待ち
            isWaitingForInput = true;
        }
        else
        {
            winImage.gameObject.SetActive(false);
            loseImage.gameObject.SetActive(true);
            restartButton.SetActive(true);

            if (seSource != null && loseSE != null)
                seSource.PlayOneShot(loseSE);

            // 敗北時はクリック待ちしない
            isWaitingForInput = false;
        }

        if (bgmSource != null)
            bgmSource.Stop();
    }

    void UpdateUI()
    {
        if (playerScoreText != null)
            playerScoreText.text = "" + playerScore;
        if (enemyScoreText != null)
            enemyScoreText.text = "" + enemyScore;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ReturnToMap()
    {
        StartCoroutine(FadeAndLoad());
    }

    IEnumerator FadeAndLoad()
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        // 勝利時の登録処理
        if (finalIsWin && K_GameManager.Instance != null)
        {
            string enemyId = K_GameManager.Instance.currentEnemyId;

            if (!string.IsNullOrEmpty(enemyId))
            {
                if (!K_GameManager.Instance.defeatedEnemyIds.Contains(enemyId))
                    K_GameManager.Instance.defeatedEnemyIds.Add(enemyId);

                if (!K_GameManager.Instance.unlockedItemIds.Contains(enemyId))
                    K_GameManager.Instance.unlockedItemIds.Add(enemyId);
            }
        }

        SceneManager.LoadScene(NextScene);
    }

    IEnumerator FadeAndLoadFromExit()
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        // EXITは登録処理しない
        SceneManager.LoadScene("yuanpeiyu");
    }

    public void ExitToMap()
    {
        StartCoroutine(FadeAndLoadFromExit());
    }
}
