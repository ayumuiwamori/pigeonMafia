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
    bool waitForKeyRelease = false;

    System.Action onFinishCallback;

    void Start()
    {
        background.SetActive(false);
        if (nextIcon != null)
            nextIcon.SetActive(false);
    }

    public void ShowMessage(string message, System.Action onFinished)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }

        onFinishCallback = onFinished;

        background.SetActive(true);
        messageText.text = "";
        nextIcon.SetActive(false);

        isTyping = true;
        isWaitingInput = false;
        waitForKeyRelease = true;

        currentCoroutine = StartCoroutine(TypeMessage(message));
    }

    IEnumerator TypeMessage(string message)
    {
        /*// 1文字ずつ表示
        foreach (char c in message)
        {
            messageText.text += c;
            yield return new WaitForSeconds(charInterval);
        }

        // 全表示後、入力待ち
        isWaitingInput = true;

        // Eキーが押されるまで待つ
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));

        background.SetActive(false);
        isWaitingInput = false;*/

        // Eキーを一度離すまで待つ
        while (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E))
                waitForKeyRelease = false;

            yield return null;
        }

        for (int i = 0; i < message.Length; i++)
        {
            // ★ 表示中に E → 全文表示
            if (Input.GetKeyDown(KeyCode.E))
            {
                messageText.text = message;
                break;
            }

            messageText.text += message[i];
            yield return new WaitForSecondsRealtime(charInterval);
        }

        isTyping = false;
        isWaitingInput = true;

        // 点滅開始
        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());

        // 入力待ち
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));

        Close();
    }

    // 外から今入力待ちかを見れるように
    public bool IsWaitingInput()
    {
        return isWaitingInput || isTyping;
    }

    IEnumerator BlinkNextIcon()
    {
        while (true)
        {
            nextIcon.SetActive(!nextIcon.activeSelf);
            yield return new WaitForSecondsRealtime(blinkInterval);
        }
    }

    void Close()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        background.SetActive(false);
        nextIcon.SetActive(false);

        isWaitingInput = false;

        onFinishCallback?.Invoke();
        onFinishCallback = null;
    }
}
