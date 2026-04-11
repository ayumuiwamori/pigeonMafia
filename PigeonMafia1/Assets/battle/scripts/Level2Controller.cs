using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class Level2Controller : MonoBehaviour
{
    // ミス管理
    private int missCount = 0; // 現在のミス回数
    [SerializeField] private int maxMiss = 3; // 許容ミス数

    [Header("Miss UI")]
    [SerializeField] private TextMeshProUGUI missText; // ミス表示

    [Header("UI")]
    public Image directionImage; // 矢印画像
    public TextMeshProUGUI timeText; // 時間表示
    public GameObject restartButton;

    [Header("Arrow Sprites")]
    public Sprite upArrow;
    public Sprite downArrow;
    public Sprite leftArrow;
    public Sprite rightArrow;

    [Header("Result Images")]
    public Image winImage;
    public Image loseImage;
    public Image greatImage;

    [Header("Game Settings")]
    public float gameTime = 10f; // 制限時間
    public float arrowChangeInterval = 2f; // 矢印制限時間
    public float greatDisplayTime = 0.5f; // Great表示時間

    [Header("Audio")]
    public AudioSource bgmSource;
    public AudioSource seSource;
    public AudioClip correctSE;

    [Header("Time Slider")]
    [SerializeField] private Slider timeSlider; // 全体時間

    [Header("Arrow Time Slider")]
    [SerializeField] private Slider arrowTimeSlider; // 矢印時間

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    [SerializeField] AudioClip winSE;
    [SerializeField] AudioClip loseSE;

    private bool isWaitingForInput = false; // 勝利後クリック待ち
    private bool finalIsWin = false; // 勝敗結果

    private float timer; // 全体タイマー
    private float arrowTimer; // 矢印タイマー
    private bool isGameOver = false;

    // 正解キー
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

        // 最初の矢印生成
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

        // 全体時間カウント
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

        // 矢印制限時間
        arrowTimer -= Time.deltaTime;

        if (arrowTimeSlider != null)
        {
            arrowTimeSlider.value = Mathf.Clamp01(arrowTimer / arrowChangeInterval);
        }

        // 入力間に合わなかった → 負け
        if (arrowTimer <= 0)
        {
            Lose();
        }

        // 入力チェック
        CheckInput();
    }

    void NextArrow()
    {
        // ランダムで矢印を決定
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

        // タイマーリセット
        arrowTimer = arrowChangeInterval;

        if (arrowTimeSlider != null)
            arrowTimeSlider.value = 1f;   // 初期化
    }

    void CheckInput()
    {
        if (Input.anyKeyDown)
        {
            // 正解
            if (Input.GetKeyDown(correctKey1) || Input.GetKeyDown(correctKey2))
            {
                // SE再生
                if (seSource != null && correctSE != null)
                    seSource.PlayOneShot(correctSE);

                // Great表示
                if (greatImage != null)
                    StartCoroutine(ShowGreat());

                // 次の矢印へ
                NextArrow();
            }
            // 不正解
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

                // ミス上限で敗北
                if (missCount >= maxMiss)
                {
                    Lose();
                }
            }
        }
    }

    System.Collections.IEnumerator ShowGreat()
    {
        // 一瞬Great表示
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

        // 敗北時はクリック待ちしない
        isWaitingForInput = false;
    }

    public void Restart()
    {
        // リスタート
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ReturnToMap()
    {
        // フェードして戻る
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

        // 勝利時データ保存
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
        // EXIT用フェード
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
