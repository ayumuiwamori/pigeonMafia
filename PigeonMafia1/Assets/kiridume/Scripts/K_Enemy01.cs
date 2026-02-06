using UnityEngine;
using UnityEngine.SceneManagement;

public class K_Enemy01 : MonoBehaviour
{
    [Header("遷移シーン")]
    [SerializeField] string nextSceneName = "Level1Scene";

    bool isTransitioning = false;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isTransitioning) return;

        // 衝突したオブジェクトが敵かどうかを判定
        if (collision.gameObject.CompareTag("Player"))
        {
            StartBattle();
        }
    }
    void StartBattle()
    {
        isTransitioning = true;

        // ゲーム停止（必要なければ消してOK）
        Time.timeScale = 0f;

        // BGM停止
        if (K_BGMManager.Instance != null)
            K_BGMManager.Instance.StopBGM();

        // 足音などSE停止
        if (SEManager.Instance != null)
            SEManager.Instance.StopFootstep();

        // ゲーム再開してからシーン遷移
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}
