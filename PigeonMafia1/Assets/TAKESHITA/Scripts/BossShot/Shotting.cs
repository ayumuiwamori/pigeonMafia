using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Shotting : MonoBehaviour
{
    public GameObject BossObj;
    private Rigidbody2D rb;
    private bool isHit;
    private int hitCou;
    private int bulletCou;
    public GameObject HitObj;
    public GameObject BulletObj;
    private Text HitTxt;
    private Text BulletTxt;

    public GameObject RerultObj;
    private Text RerultTxt;

    public bool isPlay;
    private int isWin;
    private float couDown;

    public GameObject CHObj;
    private SpriteRenderer CHSp;
    public Sprite nSp;
    public Sprite hSp;
    public Sprite mSp;
    private bool sp;
    private bool isMiss;
    private float spVal;

    private BossRandomMove bossMove;

    [Header("勝利条件")]
    [SerializeField] private int winHitCount = 2;   //何回当てれば勝ちか

    private int missCou;   //ミス回数

    public GameObject MissObj;
    private Text MissTxt;

    void Start()
    {
        bossMove = BossObj.GetComponent<BossRandomMove>();

        MissTxt = MissObj.GetComponent<Text>();

        rb = this.GetComponent<Rigidbody2D>();

        HitTxt = HitObj.GetComponent<Text>();
        BulletTxt = BulletObj.GetComponent<Text>();
        RerultTxt = RerultObj.GetComponent<Text>();
        CHSp = CHObj.GetComponent<SpriteRenderer>();
        sp = false;
        isMiss = true;
        CHSp.sprite = nSp;
        spVal = 0;
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlay)
        {
            RerultTxt.enabled = false;
            if (Input.GetMouseButtonDown(0))
            {
                sp = true;

                if (isHit == true)
                {
                    hitCou++;
                    isMiss = false;
                }
                else
                {
                    missCou++;          //ミス加算
                    isMiss = true;
                }

                bulletCou--;
                spVal = 0.5f;
            }
            if (sp)
            {
                if (isMiss)
                {
                    CHSp.sprite = mSp;
                }
                else
                {
                    CHSp.sprite = hSp;
                }
            }
            else
            {
                CHSp.sprite = nSp;
            }

            spVal -= Time.deltaTime;

            if (spVal <= 0)
            {
                sp = false;
            }

            Debug.Log(isHit);

            HitTxt.text = hitCou.ToString();
            //BulletTxt.text = bulletCou - hitCou.ToString();
            if (bulletCou <= 0)
            {
                isWin = 1;
                isPlay = false;

                if (bossMove != null)
                    bossMove.StopMoving();
            }

            if (hitCou >= winHitCount)
            {
                isWin = 2;
                isPlay = false;

                if (bossMove != null)
                    bossMove.StopMoving();
            }

            HitTxt.text = hitCou.ToString();
            MissTxt.text = missCou.ToString();
            BulletTxt.text = "残弾 : " + bulletCou.ToString();
        }
        else
        {
            RerultTxt.enabled = true;
            switch (isWin)
            {
                case 0:
                    couDown -= Time.deltaTime;
                    if (couDown > 1f)
                    {
                        RerultTxt.text = "Ready?";
                    }
                    else if (couDown <= 1f && couDown >= 0f)
                    {
                        RerultTxt.text = "Go!";
                    }
                    else
                    {
                        isPlay = true;

                        if (bossMove != null)
                        {
                            bossMove.StartMoving();
                        }

                    }
                    break;
                case 1:
                    RerultTxt.text = "You Lose";
                    break;
                case 2:
                    SceneManager.LoadScene("BossBusted");
                    break;
                default:
                    break;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            isHit = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            isHit = false;
        }
    }

    void Init()
    {
        isPlay = false;
        isHit = false;
        hitCou = 0;
        bulletCou = 20;
        isWin = 0;
        couDown = 3f;
        missCou = 0;
    }
}
