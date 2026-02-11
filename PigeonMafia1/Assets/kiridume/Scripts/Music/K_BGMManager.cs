using UnityEngine;

public class K_BGMManager : MonoBehaviour
{
    public static K_BGMManager Instance;

    public AudioSource bgmSource;

    [Range(0f, 1f)]
    public float bgmVolume = 0.3f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // ï€ë∂Ç≥ÇÍÇΩâπó Çì«Ç›çûÇ›
        bgmVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("BGM_VOLUME", 0.3f));
        Debug.Log("Loaded BGM_VOLUME = " + bgmVolume);
    }

    void Start()
    {
        ApplyVolume();
    }

    public void PlayBGM(AudioClip clip, float volume = 0f)
    {
        if (bgmSource.clip != clip)
        {
            bgmSource.clip = clip;
        }

        bgmSource.loop = true;
        ApplyVolume();

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void SetVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        ApplyVolume();
        // ï€ë∂
        PlayerPrefs.SetFloat("BGM_VOLUME", bgmVolume);
    }

    void ApplyVolume()
    {
        if (bgmSource != null)
        {
            bgmSource.volume = bgmVolume;
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }
}
