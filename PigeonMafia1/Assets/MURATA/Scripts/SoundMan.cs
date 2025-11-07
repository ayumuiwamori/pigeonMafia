using UnityEngine;
using UnityEngine.Audio;
using System.Collections;
public class SoundMan : MonoBehaviour

{
    [SerializeField]
    AudioMixer mixer;

    void Start()
    {

    }

    void Update()
    {

    }

    public void ChangeBGMVol(float v)
    {
        mixer.SetFloat("BGMvol", CalcDB(v));
    }
    public void ChangeSEVol(float v)
    {
        mixer.SetFloat("SEvol", CalcDB(v));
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