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

    [Header("ボス画像")]
    [SerializeField] private GameObject[] bossImages;

    private int lastImageIndex = -1;  // 前回の画像番号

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
            ChangeRandomImage();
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

    void ChangeRandomImage()
    {
        if (bossImages == null || bossImages.Length == 0) return;

        // 全部非表示
        foreach (GameObject img in bossImages)
        {
            img.SetActive(false);
        }

        int randomIndex;

        // 同じ画像が続かないようにする
        do
        {
            randomIndex = Random.Range(0, bossImages.Length);
        }
        while (randomIndex == lastImageIndex && bossImages.Length > 1);

        bossImages[randomIndex].SetActive(true);

        lastImageIndex = randomIndex; // 今回を記録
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
