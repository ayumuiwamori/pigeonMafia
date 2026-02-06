using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SEPlayer : MonoBehaviour
{
    [SerializeField] AudioClip seClip;
    AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (seClip == null)
        {
            Debug.LogWarning("SE Clip が設定されてないで！");
            return;
        }

        // テスト用（確認終わったら消してOK）
        // audioSource.PlayOneShot(seClip);
    }

    public void PlaySE()
    {
        if (seClip == null) return;

        audioSource.PlayOneShot(seClip);
    }
}
