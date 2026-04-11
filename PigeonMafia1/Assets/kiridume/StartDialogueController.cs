using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class StartDialogueController : MonoBehaviour
{
    // UI関連
    [Header("UI")]
    public GameObject dialogueBox; // 会話全体のUI
    public Text dialogueText; // テキスト表示
    public GameObject nextIcon; // 「次へ」アイコン

    // キャラクター表示
    [Header("画像")]
    public Image[] characterImages; // 左右の立ち絵
    public GameObject characterRoot; // 立ち絵の親オブジェクト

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
    public int[] characterSpriteIndex; // どのスプライトを使うか

    [Header("誰が話しているか")]
    public int[] characterIndex;

    [Header("内容")]
    [TextArea(2, 4)]
    public string[] dialogues;

    [Header("表示設定")]
    public float charInterval = 0.05f; // 1文字ずつ表示する速度
    public float blinkInterval = 0.5f; // 次アイコンの点滅速度

    [Header("サウンド")]
    public AudioSource seSource;
    public AudioClip typeSE; // タイピング音

    [Header("会話終了後に遷移するシーン")]
    public string nextSceneName;

    Coroutine typingCoroutine; // 文字表示コルーチン
    Coroutine blinkCoroutine; // 点滅コルーチン

    int dialogueIndex = 0; // 現在の会話番号
    bool isTyping = false; // 文字表示中か
    bool isWaitingInput = false; // 入力待ちか
    bool waitForKeyRelease = false; // 押しっぱなし防止

    CanvasGroup nextIconCanvas; // 透明度制御用

    void Start()
    {
        dialogueBox.SetActive(false); // 会話UI非表示
        dialogueText.text = ""; // テキスト初期化

        // 次アイコン初期化
        if (nextIcon != null)
        {
            nextIcon.SetActive(false);

            // CanvasGroupを取得（なければ追加）
            nextIconCanvas = nextIcon.GetComponent<CanvasGroup>();
            if (nextIconCanvas == null)
                nextIconCanvas = nextIcon.AddComponent<CanvasGroup>();
        }

        // 全キャラを半透明にする
        for (int i = 0; i < characterImages.Length; i++)
            SetAlpha(characterImages[i], 0.5f);

        // 少し待ってから会話開始
        StartCoroutine(AutoStartDialogue());
    }

    void Update()
    {
        // UIが表示されていないなら何もしない
        if (!dialogueBox.activeSelf) return;

        // 押しっぱなし防止処理
        if (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E) && !Input.GetMouseButton(0))
                waitForKeyRelease = false;
            return;
        }

        // 入力処理
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
                CompleteTyping(); // 文字を一気に表示
            else if (isWaitingInput)
                NextDialogue(); // 次へ進む
        }
    }

    IEnumerator AutoStartDialogue()
    {
        // 少し待ってから開始
        yield return new WaitForSeconds(1f);
        StartCoroutine(StartSequence());
    }

    IEnumerator StartSequence()
    {
        dialogueIndex = 0;

        yield return new WaitForSeconds(1f);

        dialogueBox.SetActive(true); // UI表示

        if (characterRoot != null)
            characterRoot.SetActive(true);

        waitForKeyRelease = true;
        StartTyping();
    }

    void StartTyping()
    {
        // 新しいセリフ開始
        dialogueText.text = "";
        isTyping = true;
        isWaitingInput = false;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        // 話しているキャラを更新
        ShowCharacter(characterIndex[dialogueIndex]);

        // 1文字ずつ表示開始
        typingCoroutine = StartCoroutine(TypeMessage(dialogues[dialogueIndex]));
    }

    IEnumerator TypeMessage(string message)
    {
        // 1文字ずつ表示
        for (int i = 0; i < message.Length; i++)
        {
            dialogueText.text += message[i];

            // タイプSE再生
            if (typeSE != null && seSource != null)
                seSource.PlayOneShot(typeSE);

            yield return new WaitForSecondsRealtime(charInterval);
        }

        // 表示完了
        isTyping = false;
        isWaitingInput = true;

        // 次アイコン点滅
        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    void CompleteTyping()
    {
        // スキップ処理（全文表示）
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
        // 次のセリフ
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
        // 会話終了 → シーン遷移
        dialogueBox.SetActive(false);
        SceneManager.LoadScene(nextSceneName);
    }

    IEnumerator BlinkNextIcon()
    {
        // 次アイコンをフェード点滅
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
        // 話しているキャラを強調表示
        if (characterImages.Length < 2) return;
        if (dialogueIndex >= characterIndex.Length) return;
        if (dialogueIndex >= characterSpriteIndex.Length) return;

        Image leftImg = characterImages[0];
        Image rightImg = characterImages[1];

        int spriteIdx = characterSpriteIndex[dialogueIndex];

        // 両方暗くする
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