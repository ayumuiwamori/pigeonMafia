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
    public int enemyScorePerSecond = 1;  // 敌人每秒加分
    public float gameTime = 10f;         // 游戏总时长

    [Header("Audio")]
    public AudioSource bgmSource;        // 背景音乐

    [Header("SE")]
    [SerializeField] AudioSource seSource;   // 効果音用
    [SerializeField] AudioClip winSE;        // 勝利SE
    [SerializeField] AudioClip loseSE;

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    private int playerScore = 0;
    private int enemyScore = 0;
    private float timer;
    private bool isGameOver = false;

    private bool isWaitingForInput = false;
    private bool finalIsWin = false;

    void Start()
    {
        timer = gameTime;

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

        // 每秒敌人加分
        InvokeRepeating(nameof(EnemyAddScore), 1f, 1f);
    }

    void Update()
    {
        // ★ リザルト後の入力待ち
        if (isWaitingForInput)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                ReturnToMap();
            }
            return;
        }

        if (isGameOver) return;

        // 游戏倒计时
        timer -= Time.deltaTime;
        timeText.text = "" + Mathf.Ceil(timer);

        if (timer <= 0)
        {
            EndGame();
        }

        // 可选：空格键加分
        if (Input.GetKeyDown(KeyCode.Space))
            PlayerAddScore();
    }

    void EnemyAddScore()
    {
        if (isGameOver) return;
        enemyScore += enemyScorePerSecond;
        UpdateUI();
    }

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

        //bool isWin = playerScore > enemyScore;

        finalIsWin = playerScore > enemyScore;

        if (finalIsWin)
        {
            winImage.gameObject.SetActive(true);
            loseImage.gameObject.SetActive(false);
            restartButton.SetActive(false);

            if (seSource != null && winSE != null)
                seSource.PlayOneShot(winSE);
        }
        else
        {
            winImage.gameObject.SetActive(false);
            loseImage.gameObject.SetActive(true);
            restartButton.SetActive(true);

            if (seSource != null && loseSE != null)
                seSource.PlayOneShot(loseSE);
        }

        if (bgmSource != null)
            bgmSource.Stop();

        // ★ 入力待ち開始
        isWaitingForInput = true;

        /*
        if (playerScore > enemyScore)
        {
            // 玩家胜利
            winImage.gameObject.SetActive(true);
            loseImage.gameObject.SetActive(false);
            restartButton.SetActive(false); // 胜利不显示Restart

            // ★ 勝利SE再生
            if (seSource != null && winSE != null)
                seSource.PlayOneShot(winSE);
        }
        else
        {
            // 玩家失败
            winImage.gameObject.SetActive(false);
            loseImage.gameObject.SetActive(true);
            restartButton.SetActive(true); // 失败可以重开
        }

        // 停止 BGM
        if (bgmSource != null)
            bgmSource.Stop();*/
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
    {/*
        if (finalIsWin)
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

        SceneManager.LoadScene("yuanpeiyu");*/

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

        // ▼ 勝利時の登録処理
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

        SceneManager.LoadScene("yuanpeiyu");
    }
}
