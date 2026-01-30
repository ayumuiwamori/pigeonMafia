using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
    private float spd;
    private Vector3 ang;
    public bool isGame;
    private Rigidbody2D rb;
    public GameObject reObj;
    private Text reTxt;
    private SpriteRenderer PlayerSp;
    [SerializeField]
    private Sprite[] UpSp;
    [SerializeField]
    private Sprite[] DownSp;
    [SerializeField]
    private Sprite[] LeftSp;
    [SerializeField]
    private Sprite[] RightSp;

    public GameObject myLight;
    private Light2D lightImg;
    private float walk;
    private int spIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spd = 0.005f;
        ang = transform.eulerAngles;
        isGame = true;
        rb = GetComponent<Rigidbody2D>();
        reTxt = reObj.GetComponent<Text>();
        PlayerSp = GetComponent<SpriteRenderer>();
        lightImg = myLight.GetComponent<Light2D>();
        walk = 0;
        spIndex = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGame)
        {
            if (Input.GetKey(KeyCode.W))
            {
                transform.Translate(0, spd, 0);
                ang.z = 0f;
                transform.eulerAngles = ang;
                PlayerSp.sprite = UpSp[spIndex];
                lightImg.lightCookieSprite = UpSp[spIndex];
                Anim();
            }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(0, spd, 0);
                ang.z = 180f;
                transform.eulerAngles = ang;
                PlayerSp.sprite = DownSp[spIndex];
                lightImg.lightCookieSprite = DownSp[spIndex];
                Anim();
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.Translate(0, spd, 0);
                ang.z = 90f;
                transform.eulerAngles = ang;
                PlayerSp.sprite = LeftSp[spIndex];
                lightImg.lightCookieSprite = LeftSp[spIndex];
                Anim();
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(0, spd, 0);
                ang.z = -90f;
                transform.eulerAngles = ang;
                PlayerSp.sprite = RightSp[spIndex];
                lightImg.lightCookieSprite = RightSp[spIndex];
                Anim();
            }
            transform.position = new Vector2(
                Mathf.Clamp(transform.position.x, -9f, 9f),
                Mathf.Clamp(transform.position.y, -4.5f, 4.5f)
                );
        }
        else
        {
            reTxt.text = "ƒ{ƒX‚ð‚Â‚©‚Ü‚¦‚½B";
        }
    }

    private void Anim()
    {
        walk += Time.deltaTime;
        if(walk >= spd * 100)
        {
            if(spIndex == 0)
            {
                spIndex = 1;
            }
            else
            {
                spIndex = 0;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Boss")
        {
            isGame = false;
        }
    }
}
