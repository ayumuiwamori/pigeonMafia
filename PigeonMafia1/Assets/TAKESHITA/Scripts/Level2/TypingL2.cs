using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class TypingL2 : MonoBehaviour
{
    private int[] typeId;
    private char[] typeList;
    private int[] typeIdArr;
    public GameObject wordObj;
    private SpriteRenderer wordSp;
    private int Idindex;
    private int gameState;
    private int gameIndex;
    private float score;
    public Slider scoreSlider;
    private float maxScore;
    private float scoreVal, scoreTime;
    private float timeLimit, time;
    public GameObject timeObj;
    private Text timeTxt;
    public GameObject resultObj;
    public GameObject vicObj;
    public GameObject loseObj;
    private SpriteRenderer resultSp;

    [SerializeField]
    private Sprite Up;
    [SerializeField]
    private Sprite Down;
    [SerializeField]
    private Sprite Left;
    [SerializeField]
    private Sprite Right;
    [SerializeField]
    private Sprite Great;
    [SerializeField]
    private Sprite Miss;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        typeId = new int[] {
            0, 1, 2, 3
        };
        typeIdArr = new int[6];
        wordSp = wordObj.GetComponent<SpriteRenderer>();
        timeTxt = timeObj.GetComponent<Text>();
        maxScore = typeIdArr.Length * 5;
        scoreSlider.maxValue = maxScore;
        scoreVal = 0.25f;
        timeLimit = 20f;
        gameState = 0;
        resultSp = resultObj.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (typeIdArr[gameIndex])
        { 
            case 0:
                wordSp.sprite = Up;
                break;
            case 1:
                wordSp.sprite = Down;
                break;
            case 2:
                wordSp.sprite = Left;
                break;
            case 3:
                wordSp.sprite = Right;
                break;
            default:
                break;
        }

        switch (gameState)
        {
            case 0:
                Init();
                CreateWord();
                gameState = 1;
                break;
            case 1:
                if (Input.GetKeyDown(KeyCode.UpArrow))
                {
                    if (typeIdArr[gameIndex] == 0)
                    {
                        ScoreUpdate();
                    }
                    else
                    {
                        gameState = 3;
                    }
                }
                else if (Input.GetKeyDown(KeyCode.DownArrow))
                {
                    if (typeIdArr[gameIndex] == 1)
                    {
                        ScoreUpdate();
                    }
                    else
                    {
                        gameState = 3;
                    }
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    if (typeIdArr[gameIndex] == 2)
                    {
                        ScoreUpdate();
                    }
                    else
                    {
                        gameState = 3;
                    }
                }
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    if (typeIdArr[gameIndex] == 3)
                    {
                        ScoreUpdate();
                    }
                    else
                    {
                        gameState = 3;
                    }
                }
                if (score >= typeIdArr.Length * 5)
                {
                    gameState = 2;
                }
                scoreSlider.value = score;
                scoreTime += Time.deltaTime;
                if (scoreVal <= scoreTime && score > 0)
                {
                    score -= 0.1f;
                    scoreTime = 0f;
                }
                time += Time.deltaTime;
                timeTxt.text = (timeLimit - time).ToString("f1");
                if (time >= timeLimit)
                {
                    gameState = 3;
                }
                break;
            case 2:
                vicObj.SetActive(true);
                break;
            case 3:
                loseObj.SetActive(true);
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    gameState = 0;
                }
                break;
            //case 4:

                //if (Input.GetKeyDown(KeyCode.Space))
                //{
                //    gameState = 0;
                //}
                //break;
            default:
                break;

        }
    }

    private void Init()
    {
        gameIndex = 0;
        score = 0f;
        scoreTime = 0f;
        time = 0f;
        vicObj.SetActive(false);
        loseObj.SetActive(false);
    }

    private void ScoreUpdate()
    {
        gameIndex++;
        score += 1f;
        currentWord = currentWord.Remove(0, 2);
        if (gameIndex >= typeIdArr.Length)
        {
            CreateWord();
            gameIndex = 0;
        }
    }

    private void CreateWord()
    {
        for (int i = 0; i < typeIdArr.Length; i++)
        {
            Idindex = Random.Range(0, typeId.Length);
            typeIdArr[i] = typeId[Idindex];
        }

    }


}
