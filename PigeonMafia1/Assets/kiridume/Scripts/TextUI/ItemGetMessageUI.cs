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

    Coroutine typingCoroutine;
    Coroutine blinkCoroutine;

    bool isTyping = false;
    bool isWaitingInput = false;
    bool waitForKeyRelease = false;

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
        //追加
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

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

        waitForKeyRelease = true; // ← 追加

        StartTyping();
        /*isTyping = true;
        isWaitingInput = false;
        //waitForKeyRelease = true;

        currentCoroutine = StartCoroutine(TypeMessage(messages[currentIndex]));*/
    }

    void Update()
    {
        if (!background.activeSelf) return;

        // Eキーを一度離すまで待つ
        if (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E))
                waitForKeyRelease = false;

            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isTyping)
            {
                // 文章を即全文表示
                CompleteTyping();
            }
            else if (isWaitingInput)
            {
                NextMessage();
            }
        }
    }

    void StartTyping()
    {
        messageText.text = "";
        isTyping = true;
        isWaitingInput = false;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        typingCoroutine = StartCoroutine(TypeMessage(messages[currentIndex]));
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

        for (int i = 0; i < message.Length; i++)
        {
            messageText.text += message[i];

            if (typeSE != null && audioSource != null)
                audioSource.PlayOneShot(typeSE);

            yield return new WaitForSecondsRealtime(charInterval);
        }

        isTyping = false;
        isWaitingInput = true;

        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    void CompleteTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        // すでに点滅中なら止める
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        messageText.text = messages[currentIndex];
        isTyping = false;
        isWaitingInput = true;

        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    void NextMessage()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        currentIndex++;

        if (currentIndex < messages.Length)
        {
            StartTyping();
        }
        else
        {
            Close();
        }
    }
    /*
    // 外から今入力待ちかを見れるように
    public bool IsWaitingInput()
    {
        return isWaitingInput || isTyping;
    }*/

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

    public bool IsShowing()
    {
        return background.activeSelf;
    }

    public int GetCurrentIndex()
    {
        return currentIndex;
    }
}
