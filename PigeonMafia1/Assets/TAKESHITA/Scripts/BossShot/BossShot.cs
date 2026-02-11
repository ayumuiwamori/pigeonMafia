using UnityEngine;

public class BossShot : MonoBehaviour
{
    private Vector3 mouPos, pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        mouPos = Input.mousePosition;
        pos = Camera.main.ScreenToWorldPoint(new Vector3(mouPos.x, mouPos.y, 1f));
        transform.position = pos;
    }
}
