using UnityEngine;

public class Busted : MonoBehaviour
{
    public GameObject BossObj;
    private SpriteRenderer BossSR;
    public Sprite BustedSp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BossSR = BossObj.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnClick()
    {
        BossSR.sprite = BustedSp;
    }
}
