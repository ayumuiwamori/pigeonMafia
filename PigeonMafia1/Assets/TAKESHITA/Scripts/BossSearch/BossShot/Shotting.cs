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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
        InObj.SetActive(false);
        OutObj.SetActive(false);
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
                bulletCou--;
                spVal = 0.5f;
            }
            if (sp)
            {
                if(isMiss)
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

            HitTxt.text = "“–‚½‚Á‚½”" + hitCou.ToString();
            BulletTxt.text = "Žc‚è’e”" + bulletCou.ToString();
            if (bulletCou <= 0)
            {
                isWin = 1;
                isPlay = false;
            }
            if (hitCou >= 2)
            {
                isWin = 2;
                isPlay = false;
            }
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
        if (collision.gameObject.name == "Boss")
        {
            isHit = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Boss")
        {
            isHit = false;
        }
    }

    void Init()
    {
        isPlay = false;
        isHit = false;
        hitCou = 0;
        bulletCou = 5;
        isWin = 0;
        couDown = 3f;
    }
}
