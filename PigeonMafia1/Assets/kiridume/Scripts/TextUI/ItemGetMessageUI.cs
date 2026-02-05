using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ItemGetMessageUI : MonoBehaviour
{
    public GameObject background; // TextBackGround
    public Text messageText;       // ItemGetText

    [Header("表示設定")]
    public float charInterval = 0.05f;   // 1文字ごとの表示間隔
    public float displayTime = 2f;        // 全表示後に消えるまでの時間

    Coroutine currentCoroutine;

    void Start()
    {
        background.SetActive(false);
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        background.SetActive(true);

        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }

        background.SetActive(true);
        messageText.text = "";

        currentCoroutine = StartCoroutine(TypeMessage(message));
    }

    IEnumerator TypeMessage(string message)
    {
        // 1文字ずつ表示
        foreach (char c in message)
        {
            messageText.text += c;
            yield return new WaitForSeconds(charInterval);
        }

        yield return new WaitForSeconds(displayTime);
        background.SetActive(false);
    }
}
