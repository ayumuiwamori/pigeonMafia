using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class StartDialogueController : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialogueBox;
    public Text dialogueText;
    public GameObject nextIcon;

    [Header("画像")]
    public Image[] characterImages;
    public GameObject characterRoot;

    [Header("立ち絵スプライト")]
    public Sprite[] enemySprites;
    public Sprite[] playerSprites;

    [Header("立ち絵サイズ")]
    public Vector2[] playerSpriteSizes;
    public Vector2[] enemySpriteSizes;

    [Header("立ち絵位置")]
    public Vector2[] playerSpritePositions;
    public Vector2[] enemySpritePositions;

    [Header("誰の何番目の立ち絵か")]
    public int[] characterSpriteIndex;

    [Header("誰が話しているか")]
    public int[] characterIndex;

    [Header("内容")]
    [TextArea(2, 4)]
    public string[] dialogues;

    [Header("表示設定")]
    public float charInterval = 0.05f;
    public float blinkInterval = 0.5f;

    [Header("サウンド")]
    public AudioSource seSource;
    public AudioClip typeSE;

    [Header("会話終了後に遷移するシーン")]
    public string nextSceneName;

    Coroutine typingCoroutine;
    Coroutine blinkCoroutine;

    int dialogueIndex = 0;
    bool isTyping = false;
    bool isWaitingInput = false;
    bool waitForKeyRelease = false;

    CanvasGroup nextIconCanvas;

    void Start()
    {
        /*if (characterRoot != null)
            characterRoot.SetActive(false);*/

        dialogueBox.SetActive(false);
        dialogueText.text = "";

        if (nextIcon != null)
        {
            nextIcon.SetActive(false);
            nextIconCanvas = nextIcon.GetComponent<CanvasGroup>();
            if (nextIconCanvas == null)
                nextIconCanvas = nextIcon.AddComponent<CanvasGroup>();
        }

        for (int i = 0; i < characterImages.Length; i++)
            SetAlpha(characterImages[i], 0.5f);

        StartCoroutine(AutoStartDialogue());
    }

    void Update()
    {
        if (!dialogueBox.activeSelf) return;

        if (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E) && !Input.GetMouseButton(0))
                waitForKeyRelease = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
                CompleteTyping();
            else if (isWaitingInput)
                NextDialogue();
        }
    }

    IEnumerator AutoStartDialogue()
    {
        yield return new WaitForSeconds(1f);
        StartCoroutine(StartSequence());
    }

    IEnumerator StartSequence()
    {
        dialogueIndex = 0;

        yield return new WaitForSeconds(1f);

        dialogueBox.SetActive(true);

        if (characterRoot != null)
            characterRoot.SetActive(true);

        waitForKeyRelease = true;
        StartTyping();
    }

    void StartTyping()
    {
        dialogueText.text = "";
        isTyping = true;
        isWaitingInput = false;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        ShowCharacter(characterIndex[dialogueIndex]);
        typingCoroutine = StartCoroutine(TypeMessage(dialogues[dialogueIndex]));
    }

    IEnumerator TypeMessage(string message)
    {
        for (int i = 0; i < message.Length; i++)
        {
            dialogueText.text += message[i];

            // タイプSE再生
            if (typeSE != null && seSource != null)
                seSource.PlayOneShot(typeSE);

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

        dialogueText.text = dialogues[dialogueIndex];
        isTyping = false;
        isWaitingInput = true;

        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    void NextDialogue()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        dialogueIndex++;

        if (dialogueIndex >= dialogues.Length)
            EndDialogue();
        else
            StartTyping();
    }

    void EndDialogue()
    {
        dialogueBox.SetActive(false);
        SceneManager.LoadScene(nextSceneName);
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

            nextIconCanvas.alpha = fadeIn
                ? Mathf.Lerp(0f, 1f, t)
                : Mathf.Lerp(1f, 0f, t);

            if (t >= 1f)
            {
                t = 0f;
                fadeIn = !fadeIn;
            }

            yield return null;
        }
    }

    void ShowCharacter(int speakingIndex)
    {
        if (characterImages.Length < 2) return;
        if (dialogueIndex >= characterIndex.Length) return;
        if (dialogueIndex >= characterSpriteIndex.Length) return;

        Image leftImg = characterImages[0];
        Image rightImg = characterImages[1];

        int spriteIdx = characterSpriteIndex[dialogueIndex];

        // まず両方暗くする
        SetAlpha(leftImg, 0.3f);
        SetAlpha(rightImg, 0.3f);

        if (characterIndex[dialogueIndex] == 0)// プレイヤーが話す
        {
            if (spriteIdx < playerSprites.Length)
            {
                leftImg.sprite = playerSprites[spriteIdx];

                if (spriteIdx < playerSpriteSizes.Length)
                    leftImg.rectTransform.sizeDelta = playerSpriteSizes[spriteIdx];

                if (spriteIdx < playerSpritePositions.Length)
                    leftImg.rectTransform.anchoredPosition = playerSpritePositions[spriteIdx];
            }

            SetAlpha(leftImg, 1f); // 話している側だけ明るく
        }
        else // 敵が話す
        {
            if (spriteIdx < enemySprites.Length)
            {
                rightImg.sprite = enemySprites[spriteIdx];

                if (spriteIdx < enemySpriteSizes.Length)
                    rightImg.rectTransform.sizeDelta = enemySpriteSizes[spriteIdx];

                if (spriteIdx < enemySpritePositions.Length)
                    rightImg.rectTransform.anchoredPosition = enemySpritePositions[spriteIdx];
            }

            SetAlpha(rightImg, 1f); // 話している側だけ明るく
        }
    }

    void SetAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}