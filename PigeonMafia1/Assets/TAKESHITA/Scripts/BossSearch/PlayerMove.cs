using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{
    private float spd;
    private Vector3 ang;
    public bool isGame;
    private Rigidbody2D rb;
    public GameObject reObj;
    private Text reTxt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spd = 0.005f;
        ang = transform.eulerAngles;
        isGame = true;
        rb = GetComponent<Rigidbody2D>();
        reTxt = reObj.GetComponent<Text>();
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
            }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(0, spd, 0);
                ang.z = 180f;
                transform.eulerAngles = ang;
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.Translate(0, spd, 0);
                ang.z = 90f;
                transform.eulerAngles = ang;
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(0, spd, 0);
                ang.z = -90f;
                transform.eulerAngles = ang;
            }
            transform.position = new Vector2(
                Mathf.Clamp(transform.position.x, -9f, 9f),
                Mathf.Clamp(transform.position.y, -4.5f, 4.5f)
                );
        }
        else
        {
            reTxt.text = "É{ÉXÇÇ¬Ç©Ç‹Ç¶ÇΩÅB";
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
