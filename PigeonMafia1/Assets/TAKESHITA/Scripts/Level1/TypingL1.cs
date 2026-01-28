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
    public GameObject JudgeObj;
    private Text judgeTxt;
    public GameObject ScoreObj;
    private Text scoreTxt;
    public GameObject PlayerObj;
    public GameObject EnemyObj;
    private int gameState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyVal = 0.15f;
        timerTxt = TimerObj.GetComponent<Text>();
        judgeTxt = JudgeObj.GetComponent<Text>();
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
            case 1:
                if (Input.GetKeyDown(KeyCode.Space) && timer > 0)
                {
                    mp += 1;
                    PlayerObj.transform.localScale += new Vector3(0.05f, 0.05f, 0);
                }
                enemyVal -= Time.deltaTime;
                if (enemyVal <= 0 && timer > 0)
                {
                    enemyMp += 1;
                    EnemyObj.transform.localScale += new Vector3(0.05f, 0.05f, 0);
                    //enemyVal = 0.15f;
                    enemyVal = Random.Range(0.1f, 0.2f);
                }
                timer -= Time.deltaTime;
                timerTxt.text = "残り：" + timer.ToString("f1") + "秒";
                if (timer <= 0)
                {
                    timerTxt.text = "タイムアップ！";
                    timer = 0;
                    scoreTxt.text = "スコア：" + mp;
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
                judgeTxt.text = "You Win!";
                if (Input.GetKeyDown(KeyCode.E))
                {
                    //ScreenManager.LoadScene("");
                }
                break;
            case 3:
                judgeTxt.text = "You Lose...";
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
        judgeTxt.text = " ";
        scoreTxt.text = " ";
        gameState = 1;
        mp = 0;
    }
}
