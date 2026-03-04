using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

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

    [Header("UI Images")]
    [SerializeField] Image winImage;
    [SerializeField] Image loseImage;

    [Header("Audio")]
    [SerializeField] AudioSource bgmSource;

    [Header("SE")]
    [SerializeField] AudioSource seSource;
    [SerializeField] AudioClip winSE;
    [SerializeField] AudioClip loseSE;

    [Header("Shot SE")]
    [SerializeField] AudioClip shotSE;

    [Header("Ready SE")]
    [SerializeField] AudioClip readySE;
    [SerializeField] AudioClip goSE;

    private bool readySEPlayed = false;
    private bool goSEPlayed = false;

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    [Header("Scene Settings")]
    [SerializeField] private string winSceneName;
    [SerializeField] private string loseSceneName;

    private bool isWaitingForInput = false;
    private bool finalIsWin = false;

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
        if (isWaitingForInput)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                StartCoroutine(FadeAndLoad());
            }
            return;
        }

        if (isPlay)
        {
            RerultTxt.enabled = false;
            if (Input.GetMouseButtonDown(0))
            {
                sp = true;

                //発射SE
                if (seSource != null && shotSE != null)
                    seSource.PlayOneShot(shotSE);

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

                        if (!readySEPlayed)
                        {
                            if (seSource != null && readySE != null)
                                seSource.PlayOneShot(readySE);

                            readySEPlayed = true;
                        }
                    }
                    else if (couDown <= 1f && couDown >= 0f)
                    {
                        RerultTxt.text = "Go!";

                        if (!goSEPlayed)
                        {
                            if (seSource != null && goSE != null)
                                seSource.PlayOneShot(goSE); // ←Go用を分けたいなら別Clipに

                            goSEPlayed = true;
                        }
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
                    ShowResult(false);
                    break;

                case 2:
                    ShowResult(true);
                    break;
                default:
                    break;
            }
        }
    }

    void ShowResult(bool isWinResult)
    {
        if (isWaitingForInput) return;

        finalIsWin = isWinResult;
        isWaitingForInput = true;

        if (bgmSource != null)
            bgmSource.Stop();

        if (isWinResult)
        {
            winImage.gameObject.SetActive(true);
            loseImage.gameObject.SetActive(false);

            if (seSource != null && winSE != null)
                seSource.PlayOneShot(winSE);
        }
        else
        {
            winImage.gameObject.SetActive(false);
            loseImage.gameObject.SetActive(true);

            if (seSource != null && loseSE != null)
                seSource.PlayOneShot(loseSE);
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

    IEnumerator FadeAndLoad()
    {
        float timer = 0f;
        Color color = fadeImage.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        if (finalIsWin)
        {
            SceneManager.LoadScene(winSceneName);
        }
        else
        {
            SceneManager.LoadScene(loseSceneName);
        }
    }

    void Init()
    {
        isPlay = false;
        isHit = false;
        hitCou = 0;
        bulletCou = 100;
        isWin = 0;
        couDown = 3f;
        missCou = 0;

        readySEPlayed = false;
        goSEPlayed = false;
    }
}
