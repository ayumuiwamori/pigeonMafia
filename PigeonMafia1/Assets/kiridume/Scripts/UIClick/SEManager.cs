using UnityEngine;
using System.Collections.Generic;

public enum SEType
{
    Footstep,
    FlashlightOn,
    FlashlightOff,
    BatteryEmpty,
    SheetOpen,
    ItemGet,
    ButtonClick,
    MouseOverlap,
    BatteryGet,
    Discovery,
}

public class SEManager : MonoBehaviour
{
    public static SEManager Instance;

    [Header("SE AudioSource")]
    [SerializeField] AudioSource seSource;

    [Header("SE設定")]
    [SerializeField] List<SEData> seList = new();

    [Header("足音専用")]
    [SerializeField] AudioSource footstepSource;
    [SerializeField] AudioClip footstepClip;

    Dictionary<SEType, AudioClip> seDict;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        seDict = new Dictionary<SEType, AudioClip>();
        foreach (var se in seList)
        {
            if (!seDict.ContainsKey(se.type))
                seDict.Add(se.type, se.clip);
        }
    }

    public void Play(SEType type, float volume = 1f)
    {
        if (seSource == null) return;
        if (!seDict.ContainsKey(type)) return;

        seSource.PlayOneShot(seDict[type], volume);
    }

    public void PlayFootstep()
    {
        if (footstepSource == null || footstepClip == null) return;

        footstepSource.clip = footstepClip;
        footstepSource.Stop();        // ← 毎回リセット
        footstepSource.time = 0f;     // ← 念のため先頭に戻す
        footstepSource.Play();
    }

    public void StopFootstep()
    {
        if (footstepSource == null) return;

        if (footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }
}

[System.Serializable]
public class SEData
{
    public SEType type;
    public AudioClip clip;
}