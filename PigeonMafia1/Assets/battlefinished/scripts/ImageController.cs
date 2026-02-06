using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueController : MonoBehaviour
{
    [Header("UI 物件")]
    public GameObject image1;          // 圖片一
    public GameObject image2;          // 圖片二
    public GameObject image3;          // 圖片三
    public Button startButton;         // 開始按鈕

    [Header("對話框")]
    public GameObject dialogueBox;     // 對話框 Image（整個框）
    public TMP_Text dialogueText;      // TMP 文字

    [Header("音效")]
    public AudioSource sePlayer;       // AudioSource
    public AudioClip clickSE;          // 按鈕 SE

    [Header("對話內容")]
    [TextArea(2, 4)]
    public string[] dialogues;         // 多句對話

    private int dialogueIndex = 0;
    private bool isDialogueActive = false;

    void Start()
    {
        // 初始狀態
        image1.SetActive(true);
        image2.SetActive(false);
        image3.SetActive(false);
        dialogueBox.SetActive(false);

        startButton.onClick.AddListener(OnStartButtonClicked);
    }

    void Update()
    {
        // 對話進行中，點擊畫面顯示下一句
        if (isDialogueActive && Input.GetMouseButtonDown(0))
        {
            ShowNextDialogue();
        }
    }

    // 點擊按鈕
    void OnStartButtonClicked()
    {
        // 播放 SE
        if (clickSE != null && sePlayer != null)
        {
            sePlayer.PlayOneShot(clickSE);
        }

        // 顯示圖片二（覆蓋原本按鈕位置）
        image2.SetActive(true);
        startButton.gameObject.SetActive(false);

        // 延遲顯示圖片三並進入對話
        Invoke(nameof(ShowImage3AndStartDialogue), 2f);
    }

    void ShowImage3AndStartDialogue()
    {
        image1.SetActive(false);
        image2.SetActive(false);
        image3.SetActive(true);

        StartDialogue();
    }

    // 開始對話
    void StartDialogue()
    {
        dialogueIndex = 0;
        dialogueBox.SetActive(true);
        isDialogueActive = true;
        dialogueText.text = dialogues[dialogueIndex];
    }

    // 顯示下一句
    void ShowNextDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex >= dialogues.Length)
        {
            EndDialogue();
        }
        else
        {
            dialogueText.text = dialogues[dialogueIndex];
        }
    }

    // 結束對話
    void EndDialogue()
    {
        dialogueBox.SetActive(false);
        isDialogueActive = false;
    }
}

