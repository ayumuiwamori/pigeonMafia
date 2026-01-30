using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class SoundMan : MonoBehaviour

{

    public static SoundMan Instance;

    [SerializeField]
    AudioMixer mixer;
    void Start()
    {

    }

    void Update()
    {

    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject); // Ç∑Ç≈Ç…ãèÇΩÇÁé©ï™Çè¡Ç∑
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    
}



    public void ChangeBGMVol(float v)
    {
        mixer.SetFloat("BGM", CalcDB(v));
    }
    public void ChangeSEVol(float v)
    {
        mixer.SetFloat("SE", CalcDB(v));
    }
    public void ChangeVoiceVol(float V)
    {
        mixer.SetFloat("VoiceVol", CalcDB(V));
    }
    float CalcDB(float v)
    {
        v = Mathf.Clamp(v, 0.0001f, 1f);
        var db = Mathf.Log10(v) * 20f;

        return db;
    }
}