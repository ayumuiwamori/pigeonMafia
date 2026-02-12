using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Level2Controller : MonoBehaviour
{
    [Header("UI")]
    public Image directionImage;         
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI resultText;
    public GameObject restartButton;

    [Header("Arrow Sprites")]
    public Sprite upArrow;
    public Sprite downArrow;
    public Sprite leftArrow;
    public Sprite rightArrow;

    [Header("Game Settings")]
    public float gameTime = 10f;
    public float arrowChangeInterval = 2f;

    [Header("Audio")]
    public AudioSource bgmSource;        // 背景音乐
    public AudioSource seSource;         // 播放短音效
    public AudioClip correctSE;          // 正确按键音效

    private float timer;
    private float arrowTimer;
    private bool isGameOver = false;
    private KeyCode correctKey;

    void Start()
    {
        timer = gameTime;
        resultText.text = "";
        restartButton.SetActive(false);

        if (bgmSource != null)
            bgmSource.Play();

        NextArrow();
    }

    void Update()
    {
        if (isGameOver) return;

        // 游戏倒计时
        timer -= Time.deltaTime;
        timeText.text = "Time: " + Mathf.Ceil(timer);

        if (timer <= 0)
        {
            Win();
            return;
        }

        // 箭头倒计时
        arrowTimer -= Time.deltaTime;
        if (arrowTimer <= 0)
        {
            Lose(); // 玩家没按对，超时失败
        }

        CheckInput();
    }

    void NextArrow()
    {
        int r = Random.Range(0, 4);
        switch (r)
        {
            case 0:
                directionImage.sprite = upArrow;
                correctKey = KeyCode.W;
                break;
            case 1:
                directionImage.sprite = downArrow;
                correctKey = KeyCode.S;
                break;
            case 2:
                directionImage.sprite = leftArrow;
                correctKey = KeyCode.A;
                break;
            case 3:
                directionImage.sprite = rightArrow;
                correctKey = KeyCode.D;
                break;
        }

        arrowTimer = arrowChangeInterval;
    }

    void CheckInput()
    {
        if (Input.anyKeyDown)
        {
            if (Input.GetKeyDown(correctKey))
            {
                // 播放正确按键音效
                if (seSource != null && correctSE != null)
                    seSource.PlayOneShot(correctSE);

                NextArrow(); // 切换下一个箭头
            }
            else if (Input.GetKeyDown(KeyCode.W) ||
                     Input.GetKeyDown(KeyCode.A) ||
                     Input.GetKeyDown(KeyCode.S) ||
                     Input.GetKeyDown(KeyCode.D))
            {
                Lose(); // 按错键
            }
        }
    }

    void Win()
    {
        isGameOver = true;
        resultText.text = "<color=green>YOU WIN!</color>";
        restartButton.SetActive(false);
        if (bgmSource != null)
            bgmSource.Stop();
    }

    void Lose()
    {
        isGameOver = true;
        resultText.text = "<color=red>YOU LOSE!</color>";
        restartButton.SetActive(true);
        if (bgmSource != null)
            bgmSource.Stop();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
