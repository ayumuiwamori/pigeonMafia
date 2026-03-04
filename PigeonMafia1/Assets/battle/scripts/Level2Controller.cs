using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Level2Controller : MonoBehaviour
{
    private int missCount = 0;
    [SerializeField] private int maxMiss = 3;

    [Header("Miss UI")]
    [SerializeField] private TextMeshProUGUI missText;

    [Header("UI")]
    public Image directionImage;          // 箭头
    public TextMeshProUGUI timeText;
    public GameObject restartButton;

    [Header("Arrow Sprites")]
    public Sprite upArrow;
    public Sprite downArrow;
    public Sprite leftArrow;
    public Sprite rightArrow;

    [Header("Result Images")]
    public Image winImage;                // 胜利图片
    public Image loseImage;               // 失败图片
    public Image greatImage;              // 玩家按对提示图片

    [Header("Game Settings")]
    public float gameTime = 10f;
    public float arrowChangeInterval = 2f;    // 每几秒切换箭头
    public float greatDisplayTime = 0.5f;     // great图片显示时间

    [Header("Audio")]
    public AudioSource bgmSource;         // 背景音乐
    public AudioSource seSource;          // 音效播放
    public AudioClip correctSE;           // 正确按键音效

    [Header("Time Slider")]
    [SerializeField] private Slider timeSlider;

    [Header("Arrow Time Slider")]
    [SerializeField] private Slider arrowTimeSlider;

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    [SerializeField] AudioClip winSE;
    [SerializeField] AudioClip loseSE;

    private bool isWaitingForInput = false;
    private bool finalIsWin = false;

    private float timer;
    private float arrowTimer;
    private bool isGameOver = false;
    private KeyCode correctKey1;
    private KeyCode correctKey2;

    void Start()
    {
        timer = gameTime;
        missCount = 0;   //初期化

        if (timeSlider != null)
        {
            timeSlider.maxValue = 1f;
            timeSlider.value = 1f;
        }

        restartButton.SetActive(false);
        winImage.gameObject.SetActive(false);
        loseImage.gameObject.SetActive(false);
        greatImage.gameObject.SetActive(false);

        if (bgmSource != null)
            bgmSource.Play();

        NextArrow();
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

        // 游戏倒计时
        timer -= Time.deltaTime;

        if (timeText != null)
            timeText.text = "" + Mathf.Ceil(timer);

        if (timeSlider != null)
        {
            timeSlider.value = Mathf.Clamp01(timer / gameTime);
        }

        if (timer <= 0)
        {
            Win();
            return;
        }

        // 箭头倒计时
        arrowTimer -= Time.deltaTime;

        if (arrowTimeSlider != null)
        {
            arrowTimeSlider.value = Mathf.Clamp01(arrowTimer / arrowChangeInterval);
        }

        if (arrowTimer <= 0)
        {
            Lose(); // 超时未按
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
                correctKey1 = KeyCode.W;
                correctKey2 = KeyCode.UpArrow;
                break;
            case 1:
                directionImage.sprite = downArrow;
                correctKey1 = KeyCode.S;
                correctKey2 = KeyCode.DownArrow;
                break;
            case 2:
                directionImage.sprite = leftArrow;
                correctKey1 = KeyCode.A;
                correctKey2 = KeyCode.LeftArrow;
                break;
            case 3:
                directionImage.sprite = rightArrow;
                correctKey1 = KeyCode.D;
                correctKey2 = KeyCode.RightArrow;
                break;
        }

        arrowTimer = arrowChangeInterval;

        if (arrowTimeSlider != null)
            arrowTimeSlider.value = 1f;   // 初期化
    }

    void CheckInput()
    {
        if (Input.anyKeyDown)
        {
            if (Input.GetKeyDown(correctKey1) || Input.GetKeyDown(correctKey2))
            {
                // 播放正确音效
                if (seSource != null && correctSE != null)
                    seSource.PlayOneShot(correctSE);

                // 显示 Great 图片
                if (greatImage != null)
                    StartCoroutine(ShowGreat());

                NextArrow();
            }
            else if (Input.GetKeyDown(KeyCode.W) ||
                     Input.GetKeyDown(KeyCode.A) ||
                     Input.GetKeyDown(KeyCode.S) ||
                     Input.GetKeyDown(KeyCode.D) ||
                     Input.GetKeyDown(KeyCode.UpArrow) ||
                     Input.GetKeyDown(KeyCode.DownArrow) ||
                     Input.GetKeyDown(KeyCode.LeftArrow) ||
                     Input.GetKeyDown(KeyCode.RightArrow))
            {
                missCount++;

                if (missText != null)
                {
                    missText.text = "MISS " + missCount + " / " + (maxMiss - 1);
                }

                Debug.Log("ミス回数: " + missCount);

                if (missCount >= maxMiss)
                {
                    Lose();
                }
            }
        }
    }

    System.Collections.IEnumerator ShowGreat()
    {
        greatImage.gameObject.SetActive(true);
        yield return new WaitForSeconds(greatDisplayTime);
        greatImage.gameObject.SetActive(false);
    }

    void Win()
    {
        isGameOver = true;
        finalIsWin = true;

        winImage.gameObject.SetActive(true);
        loseImage.gameObject.SetActive(false);
        restartButton.SetActive(false);

        if (bgmSource != null)
            bgmSource.Stop();

        if (seSource != null && winSE != null)
            seSource.PlayOneShot(winSE, 1.5f);

        isWaitingForInput = true;

    }

    void Lose()
    {
        isGameOver = true;
        finalIsWin = false;

        winImage.gameObject.SetActive(false);
        loseImage.gameObject.SetActive(true);
        restartButton.SetActive(true);

        if (bgmSource != null)
            bgmSource.Stop();

        if (seSource != null && loseSE != null)
            seSource.PlayOneShot(loseSE, 1.5f);

        //isWaitingForInput = true;
        // 敗北時はクリック待ちしない
        isWaitingForInput = false;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ReturnToMap()
    {
        StartCoroutine(FadeAndLoad());
    }

    System.Collections.IEnumerator FadeAndLoad()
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

        SceneManager.LoadScene("lv2");
    }

    public void ExitToMap()
    {
        StartCoroutine(FadeAndLoadFromExit());
    }

    System.Collections.IEnumerator FadeAndLoadFromExit()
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
}
