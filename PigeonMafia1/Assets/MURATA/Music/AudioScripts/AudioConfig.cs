using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioConfig : MonoBehaviour
{
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] AudioSource seAudioSource;
    [SerializeField] AudioSource bgmAudioSource;
    [SerializeField] Slider seSlider;
    [SerializeField] Slider bgmSlider;


    private void Start()
    {
        //ÉXÉâÉCÉ_Å[ÇêGÇ¡ÇΩÇÁâπó Ç™ïœâªÇ∑ÇÈ
        bgmSlider.onValueChanged.AddListener((value) =>
        {
            value = Mathf.Clamp01(value);

            //ïœâªÇ∑ÇÈÇÃÇÕÅ|80Å`0Ç‹Ç≈ÇÃä‘
            float decibel = 20f * Mathf.Log10(value);
            decibel = Mathf.Clamp(decibel, -80f, 0f);
            audioMixer.SetFloat("BGM", decibel);
        });
        //ÉXÉâÉCÉ_Å[ÇêGÇ¡ÇΩÇÁâπó Ç™ïœâªÇ∑ÇÈ
        seSlider.onValueChanged.AddListener((value) =>
        {
            value = Mathf.Clamp01(value);

            //ïœâªÇ∑ÇÈÇÃÇÕÅ|80Å`0Ç‹Ç≈ÇÃä‘
            float decibel = 20f * Mathf.Log10(value);
            decibel = Mathf.Clamp(decibel, -80f, 0f);
            audioMixer.SetFloat("SE", decibel);
        });
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            seAudioSource.Play();
        }
    }
}
