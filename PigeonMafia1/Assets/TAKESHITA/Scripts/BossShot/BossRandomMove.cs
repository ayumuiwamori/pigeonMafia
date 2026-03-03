using UnityEngine;

public class BossRandomMove : MonoBehaviour
{
    [Header("移動間隔")]
    [SerializeField] private float moveInterval = 2f;

    [Header("画面内マージン")]
    [SerializeField] private float margin = 0.5f;

    [Header("サイズ範囲")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 1.5f;

    private float timer;
    private Camera mainCam;

    public bool isMoving = false;

    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (!isMoving) return;

        timer += Time.deltaTime;

        if (timer >= moveInterval)
        {
            timer = 0f;
            MoveToRandomPosition();
            ChangeRandomSize();
        }
    }

    void MoveToRandomPosition()
    {
        if (mainCam == null) return;

        // カメラの画面範囲を取得
        float camHeight = 2f * mainCam.orthographicSize;
        float camWidth = camHeight * mainCam.aspect;

        float minX = mainCam.transform.position.x - camWidth / 2f + margin;
        float maxX = mainCam.transform.position.x + camWidth / 2f - margin;

        float minY = mainCam.transform.position.y - camHeight / 2f + margin;
        float maxY = mainCam.transform.position.y + camHeight / 2f - margin;

        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);

        transform.position = new Vector3(randomX, randomY, transform.position.z);
    }

    void ChangeRandomSize()
    {
        float randomScale = Random.Range(minScale, maxScale);
        transform.localScale = new Vector3(randomScale, randomScale, 1f);
    }

    public void StartMoving()
    {
        isMoving = true;
        timer = 0f;
    }

    public void StopMoving()
    {
        isMoving = false;
    }
}
