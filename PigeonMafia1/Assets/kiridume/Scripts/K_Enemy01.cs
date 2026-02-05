using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using System.Collections;

public class K_Enemy01 : MonoBehaviour
{
    [Header("ムービー")]
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] string nextSceneName = "Level1Scene";

    bool isPlaying = false;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isPlaying) return;

        // 衝突したオブジェクトが敵かどうかを判定
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(PlayMovieAndLoadScene());
        }
    }
    IEnumerator PlayMovieAndLoadScene()
    {
        isPlaying = true;

        // プレイヤー操作停止（任意）
        Time.timeScale = 0f;

        videoPlayer.gameObject.SetActive(true);
        videoPlayer.Play();

        // 動画終了まで待つ
        while (videoPlayer.isPlaying)
        {
            yield return null;
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextSceneName);
    }
}
