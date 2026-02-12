using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Level1Controller : MonoBehaviour
{
    [Header("UI Text")]
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI enemyScoreText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI resultText;

    [Header("UI Buttons")]
    public GameObject restartButton;

    [Header("Game Settings")]
    public int enemyScorePerSecond = 1;  // 敌人每秒加分
    public float gameTime = 10f;         // 游戏总时长

    [Header("Audio")]
    public AudioSource bgmSource;        // 背景音乐

    private int playerScore = 0;
    private int enemyScore = 0;
    private float timer;
    private bool isGameOver = false;

    void Start()
    {
        timer = gameTime;
        restartButton.SetActive(false);
        resultText.text = "";
        UpdateUI();

        // 播放背景音乐
        if (bgmSource != null)
            bgmSource.Play();

        // 每秒敌人自动加分
        InvokeRepeating(nameof(EnemyAddScore), 1f, 1f);
    }

    void Update()
    {
        if (isGameOver) return;

        // 倒计时
        timer -= Time.deltaTime;
        timeText.text = "Time: " + Mathf.Ceil(timer);

        if (timer <= 0)
        {
            EndGame();
        }

        // 可选：空格键加分
        if (Input.GetKeyDown(KeyCode.Space))
            PlayerAddScore();
    }

    // 敌人自动加分
    void EnemyAddScore()
    {
        if (isGameOver) return;
        enemyScore += enemyScorePerSecond;
        UpdateUI();
    }

    // 玩家加分（按钮绑定）
    public void PlayerAddScore()
    {
        if (isGameOver) return;
        playerScore += 1;
        UpdateUI();
    }

    // 游戏结束逻辑
    void EndGame()
    {
        isGameOver = true;
        CancelInvoke();

        if (playerScore > enemyScore)
        {
            // 玩家赢
            resultText.text = "<color=green>YOU WIN!</color>";

            // 胜利后不显示 Restart 按钮
            restartButton.SetActive(false);

            // 停止 BGM
            if (bgmSource != null)
                bgmSource.Stop();
        }
        else
        {
            // 玩家输
            resultText.text = "<color=red>YOU LOSE!</color>";

            // 失败时显示 Restart 按钮
            restartButton.SetActive(true);

            if (bgmSource != null)
                bgmSource.Stop();
        }
    }

    // 更新 UI
    void UpdateUI()
    {
        if (playerScoreText != null)
            playerScoreText.text = "" + playerScore;

        if (enemyScoreText != null)
            enemyScoreText.text = "" + enemyScore;
    }

    // Restart 按钮绑定方法
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
