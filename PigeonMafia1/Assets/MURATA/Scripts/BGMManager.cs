using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;

    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioClip titleBGM;
    [SerializeField] AudioClip gameBGM;

    void Awake()
    {
        // Ç∑Ç≈Ç…ë∂ç›ÇµÇƒÇΩÇÁé©ï™Çè¡Ç∑
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayTitleBGM()
    {
        PlayBGM(titleBGM);
    }

    public void PlayGameBGM()
    {
        PlayBGM(gameBGM);
    }

    void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip) return; // ìØÇ∂ã»Ç»ÇÁâΩÇ‡ÇµÇ»Ç¢

        bgmSource.Stop();
        bgmSource.clip = clip;
        bgmSource.Play();
    }
}
