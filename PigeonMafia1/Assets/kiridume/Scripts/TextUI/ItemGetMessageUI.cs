using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ItemGetMessageUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject background; // TextBackGround
    public Text messageText;       // ItemGetText
    public GameObject nextIcon;   // アイコン

    [Header("表示設定")]
    public float charInterval = 0.05f;   // 1文字ごとの表示間隔
    public float blinkInterval = 0.5f;

    Coroutine currentCoroutine;
    Coroutine blinkCoroutine;

    bool isTyping = false;
    bool isWaitingInput = false;
    //bool waitForKeyRelease = false;

    System.Action onFinishCallback;
    CanvasGroup nextIconCanvas;

    [Header("サウンド")]
    public AudioClip typeSE;   // 文字送りSE
    AudioSource audioSource;

    [Header("敵メッセージBGM")]
    public AudioClip enemyMessageBGM;
    public AudioSource bgmAudioSource;

    string[] messages;
    int currentIndex = 0;

    void Start()
    {
        background.SetActive(false);

        audioSource = GetComponent<AudioSource>();

        if (nextIcon != null)
        {
            nextIcon.SetActive(false);
            nextIconCanvas = nextIcon.GetComponent<CanvasGroup>();
            if (nextIconCanvas == null)
                nextIconCanvas = nextIcon.AddComponent<CanvasGroup>();
        }
    }

    public void ShowMessage(string[] messageArray, System.Action onFinished, bool isEnemyMessage = false)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }

        messages = messageArray;
        currentIndex = 0;
        onFinishCallback = onFinished;

        background.SetActive(true);
        messageText.text = "";
        nextIcon.SetActive(false);

        // 敵メッセージのときだけBGM再生
        if (isEnemyMessage && bgmAudioSource != null && enemyMessageBGM != null)
        {
            bgmAudioSource.loop = false;
            bgmAudioSource.PlayOneShot(enemyMessageBGM);
        }

        isTyping = true;
        isWaitingInput = false;
        //waitForKeyRelease = true;

        currentCoroutine = StartCoroutine(TypeMessage(messages[currentIndex]));
    }

    IEnumerator TypeMessage(string message)
    {/*
        // Eキーを一度離すまで待つ
        while (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E))
                waitForKeyRelease = false;

            yield return null;
        }

        messageText.text = "";
        isTyping = true;

        bool skip = false;

        for (int i = 0; i < message.Length; i++)
        {
            // 表示中に E → 全文表示
            if (Input.GetKey(KeyCode.E))
            {
                skip = true;
                break;
            }

            messageText.text += message[i];

            // 文字送りSE
            if (typeSE != null && audioSource != null)
            {
                audioSource.PlayOneShot(typeSE);
            }

            yield return new WaitForSecondsRealtime(charInterval);
        }

        // スキップされた場合は全文をセット
        if (skip)
        {
            messageText.text = message;
        }

        // 表示完了
        isTyping = false;
        isWaitingInput = true;

        // 点滅開始
        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());

        // 入力待ち
        while (!Input.GetKeyDown(KeyCode.E))
        {
            yield return null;
        }

        Close();*/

        while (!Input.GetKeyDown(KeyCode.E))
        {
            yield return null;
        }

        // 次の文章があるかチェック
        currentIndex++;

        if (currentIndex < messages.Length)
        {
            // 次の文章を表示
            currentCoroutine = StartCoroutine(TypeMessage(messages[currentIndex]));
        }
        else
        {
            // すべて表示し終わったら閉じる
            Close();
        }
    }

    // 外から今入力待ちかを見れるように
    public bool IsWaitingInput()
    {
        return isWaitingInput || isTyping;
    }

    IEnumerator BlinkNextIcon()
    {
        nextIcon.SetActive(true);
        nextIconCanvas.alpha = 0f;

        float t = 0f;
        bool fadeIn = true;

        while (true)
        {
            t += Time.unscaledDeltaTime / blinkInterval;

            if (fadeIn)
                nextIconCanvas.alpha = Mathf.Lerp(0f, 1f, t);
            else
                nextIconCanvas.alpha = Mathf.Lerp(1f, 0f, t);

            if (t >= 1f)
            {
                t = 0f;
                fadeIn = !fadeIn; // フェード方向切り替え
            }

            yield return null;
        }
    }

    void Close()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        background.SetActive(false);

        if (nextIcon != null)
        {
            nextIconCanvas.alpha = 0f;
            nextIcon.SetActive(false);
        }

        // 敵メッセージBGM停止
        if (bgmAudioSource != null && bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Stop();
        }

        isWaitingInput = false;

        onFinishCallback?.Invoke();
        onFinishCallback = null;
    }
}
