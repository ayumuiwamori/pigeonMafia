using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TypingL1 : MonoBehaviour
{
    private int mp;
    public int enemyMp;
    public float timer;
    private float enemyVal;
    public GameObject TimerObj;
    private Text timerTxt;
    public GameObject VicObj;
    public GameObject LoseObj;
    public GameObject ScoreObj;
    private Text scoreTxt;
    public GameObject PlayerObj;
    //public GameObject EnemyObj;
    public int gameState;

    [SerializeField]
    private Sprite Victory;
    [SerializeField]
    private Sprite TayAgain;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyVal = 0.15f;
        timerTxt = TimerObj.GetComponent<Text>();
        judgeTxt = JudgeObj.GetComponent<SpriteRenderer>();
        scoreTxt = ScoreObj.GetComponent<Text>();
        gameState = 0;
    }

    // Update is called once per frame
    void Update()
    {
        switch (gameState)
        {
            case 0:
                Init();
                break;
            case 2:
                if (Input.GetKeyDown(KeyCode.Space) && timer > 0)
                {
                    mp += 1;
                    PlayerObj.transform.localScale += new Vector3(0.0001f, 0.0001f, 0);
                }
                enemyVal -= Time.deltaTime;
                if (enemyVal <= 0 && timer > 0)
                {
                    enemyMp += 1;
                    //EnemyObj.transform.localScale += new Vector3(0.05f, 0.05f, 0);
                    //enemyVal = 0.15f;
                    enemyVal = Random.Range(0.1f, 0.2f);
                }
                timer -= Time.deltaTime;
                timerTxt.text = timer.ToString("f1");
                if (timer <= 0)
                {
                    timer = 0;
                    scoreTxt.text = mp.ToString();
                    if (mp > enemyMp)
                    {
                        gameState = 2;
                    }
                    else
                    {
                        gameState = 3;
                    }
                }
                break;
            case 2:
                VicObj.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    //ScreenManager.LoadScene("");
                }
                break;
            case 3:
                LoseObj.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    gameState = 0;
                }
                break;
            default:
                break;

        }

    }

    private void Init()
    {
        timer = 10.0f;
        gameState = 1;
        mp = 0;
        VicObj.SetActive(false);
        LoseObj.SetActive(false);
    }
}
