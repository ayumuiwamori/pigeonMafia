using UnityEngine;
using UnityEngine.UI;  // ⭐ 改用普通 UI Text 需要的命名空间

public class DialogueController : MonoBehaviour
{
    [Header("UI 物件")]
    public GameObject image1;          // 初始图片
    public GameObject image2;          // 点击按钮后的过渡图片
    public Button startButton;         // 开始按钮

    [Header("立绘")]
    public Image characterImage;       // 立绘 Image（UI）
    public Sprite[] characterSprites;  // 每句对话对应的立绘

    [Header("对话框")]
    public GameObject dialogueBox;     // 对话框父物体
    public Text dialogueText;         // ⭐ 改为普通 UI Text（Legacy）

    [Header("音效")]
    public AudioSource sePlayer;
    public AudioClip clickSE;

    [Header("对话内容")]
    [TextArea(2, 4)]
    public string[] dialogues;

    private int dialogueIndex = 0;
    private bool isDialogueActive = false;

    void Start()
    {
        // ===== 初始状态 =====
        image1.SetActive(true);
        image2.SetActive(false);

        dialogueBox.SetActive(false);
        dialogueText.text = "";

        characterImage.gameObject.SetActive(false);

        startButton.onClick.AddListener(OnStartButtonClicked);
    }

    void Update()
    {
        // 对话中点击画面 → 下一句
        if (isDialogueActive && Input.GetMouseButtonDown(0))
        {
            ShowNextDialogue();
        }
    }

    // ===== 开始按钮 =====
    void OnStartButtonClicked()
    {
        // 播放音效
        if (clickSE != null && sePlayer != null)
        {
            sePlayer.PlayOneShot(clickSE);
        }

        // 显示过渡图，隐藏按钮
        image2.SetActive(true);
        startButton.gameObject.SetActive(false);

        // 延迟进入对话
        Invoke(nameof(StartDialogueSequence), 2f);
    }

    // ===== 切换到立绘并开始对话 =====
    void StartDialogueSequence()
    {
        image1.SetActive(false);
        image2.SetActive(false);

        characterImage.gameObject.SetActive(true);
        StartDialogue();
    }

    // ===== 开始对话 =====
    void StartDialogue()
    {
        if (dialogues == null || dialogues.Length == 0)
        {
            Debug.LogWarning("Dialogues 没有设置内容！");
            return;
        }

        dialogueIndex = 0;
        isDialogueActive = true;

        dialogueText.text = "";        // 防止残留
        dialogueBox.SetActive(true);

        UpdateDialogueAndSprite();
    }

    // ===== 下一句 =====
    void ShowNextDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex >= dialogues.Length)
        {
            EndDialogue();
        }
        else
        {
            UpdateDialogueAndSprite();
        }
    }

    // ===== 同步更新文字 + 立绘（核心） =====
    void UpdateDialogueAndSprite()
    {
        dialogueText.text = dialogues[dialogueIndex];

        if (dialogueIndex < characterSprites.Length &&
            characterSprites[dialogueIndex] != null)
        {
            characterImage.sprite = characterSprites[dialogueIndex];
        }
    }

    // ===== 结束对话 =====
    void EndDialogue()
    {
        isDialogueActive = false;

        dialogueText.text = "";               // ⭐ 清空文字（关键）
        dialogueBox.SetActive(false);
        characterImage.gameObject.SetActive(false);
    }
}