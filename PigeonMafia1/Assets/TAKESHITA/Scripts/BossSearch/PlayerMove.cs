using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    private float spd;
    public bool isGame;
    private Rigidbody2D rb;
    public GameObject reObj;
    public GameObject bustedObj;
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
    public GameObject searchLight;
    private Vector3 lightRot;
    private Vector3 lightPos;
    private Light2D lightImg;
    private float walk;
    private int spIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spd = 0.005f;
        isGame = true;
        rb = GetComponent<Rigidbody2D>();
        PlayerSp = GetComponent<SpriteRenderer>();
        lightRot = searchLight.transform.localEulerAngles;
        lightPos = searchLight.transform.localPosition;
        lightImg = myLight.GetComponent<Light2D>();
        walk = 0;
        spIndex = 0;
        reObj.SetActive(false);
        bustedObj.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGame)
        {
            if (Input.GetKey(KeyCode.W))
            {
                Move(0, spd, 0, new Vector3(0.2f, 0.4f, 0), UpSp[spIndex]);
            }
            if (Input.GetKey(KeyCode.S))
            {
                Move(0, -1 * spd, 180, new Vector3(-0.2f, -0.4f, 0), DownSp[spIndex]);
            }
            if (Input.GetKey(KeyCode.A))
            {
                Move(-1 * spd, 0, 90, new Vector3(-0.2f, -0.24f, 0), LeftSp[spIndex]);
            }
            if (Input.GetKey(KeyCode.D))
            {
                Move(spd, 0, -90, new Vector3(0.2f, -0.24f, 0), RightSp[spIndex]);
                Anim();
            }
            transform.position = new Vector2(
                Mathf.Clamp(transform.position.x, -9f, 9f),
                Mathf.Clamp(transform.position.y, -4.5f, 4.5f)
                );
        }
        else
        {
            reObj.SetActive(true);
            bustedObj.SetActive(true);
        }
    }

    private void Move(float x, float y, float Rot, Vector3 Pos, Sprite sp)
    {
        transform.Translate(x, y, 0);
        lightRot.z = Rot;
        searchLight.transform.localEulerAngles = lightRot;
        lightPos = Pos;
        searchLight.transform.localPosition = lightPos;
        PlayerSp.sprite = sp;
        lightImg.lightCookieSprite = sp;
        Anim();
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
        Debug.Log(walk);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Boss")
        {
            isGame = false;
        }
    }
}
