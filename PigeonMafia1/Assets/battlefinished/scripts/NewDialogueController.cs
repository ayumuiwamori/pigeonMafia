using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class NewDialogueController : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialogueBox;
    public Text dialogueText;
    public GameObject nextIcon;
    public Button nextButton;

    [Header("演出設定")]
    public Image characterImage;   // ← 画像を使うなら復活

    [Header("演出ディレイ")]
    public float delayBeforeImage = 1.0f;   // ボタン消えてから画像表示まで
    public float delayBeforeText2 = 1.5f;    // 画像表示からテキスト開始まで

    [Header("画像")]
    public Image[] characterImages;

    [Header("立ち絵親オブジェクト")]
    public GameObject characterRoot;

    [Header("立ち絵スプライト")]
    public Sprite[] enemySprites;   // プレイヤー用立ち絵（複数）
    public Sprite[] playerSprites;    // 敵用立ち絵（複数）

    [Header("立ち絵サイズ")]
    public Vector2[] playerSpriteSizes; // プレイヤー用スプライトのサイズ
    public Vector2[] enemySpriteSizes;  // 敵用スプライトのサイズ

    [Header("立ち絵位置")]
    public Vector2[] playerSpritePositions;
    public Vector2[] enemySpritePositions;

    [Header("誰の何番目の立ち絵か")]
    public int[] characterSpriteIndex;  // ダイアログごとに使用する立ち絵のインデックス

    [Header("誰が話しているか")]
    public int[] characterIndex;

    [Header("内容")]
    [TextArea(2, 4)]
    public string[] dialogues;

    [Header("表示設定")]
    public float charInterval = 0.05f;
    public float blinkInterval = 0.5f;

    [Header("報酬表示UI")]
    [SerializeField] private GameObject rewardPanel;   // アイテム表示用パネル
    [SerializeField] private string rewardText;

    [Header("サウンド")]
    public AudioSource seSource;
    public AudioClip typeSE;
    public AudioClip clickSE;

    [Header("シーン遷移")]
    public string victorySceneName;
    public string defeatSceneName;
    public bool isVictory = true; // ← 勝利ならtrue、敗北ならfalse

    [Header("会話後に入手するアイテム")]
    [SerializeField] private string rewardItemId;
    [SerializeField] private Interect.ItemType rewardItemType;

    Coroutine typingCoroutine;
    Coroutine blinkCoroutine;

    int dialogueIndex = 0;
    bool isTyping = false;
    bool isWaitingInput = false;
    bool waitForKeyRelease = false;
    bool isShowingReward = false;

    CanvasGroup nextIconCanvas;

    public GameObject startButtonObject;

    [Header("ボスフェード設定")]
    public bool isBossDialogue = false;

    public Image fadeImage;
    public float fadeDuration = 1.5f;
    public float rewardDelayAfterFade = 2.0f;

    bool isDialogueEnding = false;
    bool rewardTextFinished = false;

    void Start()
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(false);
        }

        if (characterRoot != null)
            characterRoot.SetActive(false);

        dialogueBox.SetActive(false);
        dialogueText.text = "";

        if (nextIcon != null)
        {
            nextIcon.SetActive(false);
            nextIconCanvas = nextIcon.GetComponent<CanvasGroup>();
            if (nextIconCanvas == null)
                nextIconCanvas = nextIcon.AddComponent<CanvasGroup>();
        }

        if (nextButton != null)
            nextButton.onClick.AddListener(OnClickNext);

        for (int i = 0; i < characterImages.Length; i++)
        {
            SetAlpha(characterImages[i], 0.5f); // 最初は暗く
        }
    }

    void SetAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    void Update()
    {
        if (isDialogueEnding)
            return;

        if (isShowingReward)
        {
            // まだ表示途中なら何もさせない
            if (!rewardTextFinished)
                return;

            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                rewardPanel.SetActive(false);
                isShowingReward = false;
                EndDialogue(); // 本当の終了
            }
            return;
        }

        if (!dialogueBox.activeSelf) return;

        if (waitForKeyRelease)
        {
            if (!Input.GetKey(KeyCode.E) && !Input.GetMouseButton(0))
                waitForKeyRelease = false;

            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            // 報酬表示中はスキップ禁止
            if (isShowingReward)
                return;

            if (isTyping)
            {
                CompleteTyping();
            }
            else if (isWaitingInput)
            {
                NextDialogue();
            }
        }
    }

    public void StartDialogueFromButton()
    {
        if (dialogues == null || dialogues.Length == 0)
            return;

        if (startButtonObject != null)
            startButtonObject.SetActive(false);

        StartCoroutine(StartSequence());
    }

    void OnClickNext()
    {
        // クリックSE
        if (clickSE != null && seSource != null)
            seSource.PlayOneShot(clickSE);

        if (isTyping)
        {
            CompleteTyping();
        }
        else if (isWaitingInput)
        {
            NextDialogue();
        }
    }

    void StartTyping()
    {
        dialogueText.text = "";
        isTyping = true;
        isWaitingInput = false;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        //変更
        if (characterIndex != null &&
            characterIndex.Length > dialogueIndex &&
            characterImages.Length > characterIndex[dialogueIndex])
        {
            ShowCharacter(characterIndex[dialogueIndex]);
        }

        typingCoroutine = StartCoroutine(TypeMessage(dialogues[dialogueIndex]));
    }

    IEnumerator TypeMessage(string message)
    {
        for (int i = 0; i < message.Length; i++)
        {
            dialogueText.text += message[i];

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
        {
            StartCoroutine(ShowRewardSequence());
        }
        else
        {
            StartTyping();
        }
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
                fadeIn = !fadeIn;
            }

            yield return null;
        }
    }

    void ShowCharacter(int speakingIndex)
    {
        if (characterImages.Length < 2) return; // 左右2つのImage

        Image leftImg = characterImages[0];   // 左 = プレイヤー
        Image rightImg = characterImages[1];  // 右 = 敵

        int spriteIdx = characterSpriteIndex.Length > dialogueIndex ? characterSpriteIndex[dialogueIndex] : 0;

        // 話しているキャラクターだけスプライトを更新
        if (characterIndex[dialogueIndex] == 0) // プレイヤーが話している
        {
            if (playerSprites.Length > spriteIdx)
            {
                leftImg.sprite = playerSprites[spriteIdx];

                if (playerSpriteSizes.Length > spriteIdx)
                    leftImg.rectTransform.sizeDelta = playerSpriteSizes[spriteIdx];

                if (playerSpritePositions.Length > spriteIdx)
                    leftImg.rectTransform.anchoredPosition = playerSpritePositions[spriteIdx];
            }
        }
        else if (characterIndex[dialogueIndex] == 1) // 敵が話している
        {
            if (enemySprites.Length > spriteIdx)
            {
                rightImg.sprite = enemySprites[spriteIdx];

                if (enemySpriteSizes.Length > spriteIdx)
                    rightImg.rectTransform.sizeDelta = enemySpriteSizes[spriteIdx];

                if (enemySpritePositions.Length > spriteIdx)
                    rightImg.rectTransform.anchoredPosition = enemySpritePositions[spriteIdx];
            }
        }

        // 明暗設定（話しているキャラだけ明るく）
        SetAlpha(leftImg, characterIndex[dialogueIndex] == 0 ? 1f : 0.3f);
        SetAlpha(rightImg, characterIndex[dialogueIndex] == 1 ? 1f : 0.3f);
    }

    IEnumerator StartSequence()
    {
        dialogueIndex = 0;

        // ボタン消えてから待つ
        yield return new WaitForSeconds(delayBeforeImage);

        // ダイアログボックスを表示
        dialogueBox.SetActive(true);

        // 立ち絵表示
        if (characterRoot != null)
            characterRoot.SetActive(true);

        // テキスト開始
        waitForKeyRelease = true;
        StartTyping();
    }

    void EndDialogue()
    {
        if (isDialogueEnding) return; // 二重防止
        isDialogueEnding = true;

        dialogueBox.SetActive(false);
        dialogueText.text = "";
        isWaitingInput = false;

        if (!string.IsNullOrEmpty(rewardItemId))
        {
            K_GameManager.Instance?.ObtainItem(rewardItemId, rewardItemType);
        }

        // 勝敗でシーン分岐
        if (isVictory)
            SceneManager.LoadScene(victorySceneName);
        else
            SceneManager.LoadScene(defeatSceneName);
    }

    IEnumerator ShowRewardSequence()
    {
        isWaitingInput = false;
        isTyping = false;

        // プレイヤー＆敵を暗くする
        for (int i = 0; i < characterImages.Length; i++)
        {
            SetAlpha(characterImages[i], 0.3f);
        }

        dialogueText.text = "";

        // ボス専用フェード処理
        if (isBossDialogue && fadeImage != null)
        {
            yield return StartCoroutine(FadeToBlack());

            yield return new WaitForSecondsRealtime(rewardDelayAfterFade);
        }

        // 報酬パネル表示
        if (rewardPanel != null)
            rewardPanel.SetActive(true);

        isShowingReward = true;

        rewardTextFinished = false;

        // タイプ表示を流用
        yield return StartCoroutine(TypeMessage(rewardText));

        rewardTextFinished = true;

        // 入手処理実行
        if (!string.IsNullOrEmpty(rewardItemId))
        {
            K_GameManager.Instance?.ObtainItem(rewardItemId, rewardItemType);
        }

        yield return null;
    }

    IEnumerator FadeToBlack()
    {
        float t = 0f;

        fadeImage.gameObject.SetActive(true);

        Color c = fadeImage.color;
        c.a = 0f;
        fadeImage.color = c;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;

            float alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
            c.a = alpha;
            fadeImage.color = c;

            yield return null;
        }

        c.a = 1f;
        fadeImage.color = c;
    }
}
