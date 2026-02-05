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

        // ゲーム停止
        Time.timeScale = 0f;

        // BGM停止
        if (K_BGMManager.Instance != null)
            K_BGMManager.Instance.StopBGM();

        // SE停止
        if (SEManager.Instance != null)
            SEManager.Instance.StopFootstep();

        videoPlayer.gameObject.SetActive(true);
        videoPlayer.Prepare();

        // 動画終了まで待つ
        while (!videoPlayer.isPrepared)
        {
            yield return null;
        }

        videoPlayer.Play();

        // 再生終了まで待つ
        while (videoPlayer.isPlaying)
        {
            yield return null;
        }

        // ゲーム再開（念のため）
        Time.timeScale = 1f;

        SceneManager.LoadScene(nextSceneName);
    }
}
