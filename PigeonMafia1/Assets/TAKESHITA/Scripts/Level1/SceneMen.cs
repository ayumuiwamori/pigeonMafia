using UnityEngine;
using UnityEngine.UI;

public class SceneMen : MonoBehaviour
{
    public GameObject PlayerObj;
    public GameObject udObj;
    public Sprite upSp;
    public Sprite downSp;
    private SpriteRenderer udImg;
    private int GameState;
    private float time;
    private float val;
    private bool isDown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        udImg = udObj.GetComponent<SpriteRenderer>();
        time = 0;
        val = 0.1f;
        isDown = false;
    }

    // Update is called once per frame
    void Update()
    {
        GameState = PlayerObj.GetComponent<TypingL1>().gameState;
        Debug.Log(time);
        if(GameState == 1)
        {
            time += Time.deltaTime;
            if(time >= val)
            {
                if(isDown)
                {
                    udImg.sprite = upSp;
                    isDown = false;
                }
                else
                {
                    udImg.sprite = downSp;
                    isDown = true;
                }
                time = 0;
            }
        }
        else
        {
            udImg.sprite = upSp;
        }
    }
}
