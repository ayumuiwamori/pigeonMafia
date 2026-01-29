using UnityEngine;


public class BossTrans : MonoBehaviour
{
    private float val;
    private float time;
    private Vector3 bossPos;
    public GameObject pObj;
    private bool isGame;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        val = 0.75f;
        time = 0f;
        bossPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        isGame = pObj.GetComponent<PlayerMove>().isGame;
        if (isGame)
        {
            time -= Time.deltaTime;
            if (time <= 0)
            {
                bossPos = new Vector3(Random.Range(-9f, 9f), Random.Range(-4.5f, 4.5f), 0);
                transform.position = bossPos;
                time = val;
            }
        }
    }
}

