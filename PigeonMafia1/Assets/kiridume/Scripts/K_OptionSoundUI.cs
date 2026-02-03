using UnityEngine;
using UnityEngine.UI;

public class K_OptionSoundUI : MonoBehaviour
{
    public Slider bgmSlider;

    void Start()
    {
        bgmSlider.minValue = 0f;
        bgmSlider.maxValue = 1f;

        // 初期値を反映
        bgmSlider.value = K_BGMManager.Instance.bgmVolume;

        // スライダーが動いたら音量変更
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
    }

    public void OnBGMVolumeChanged(float value)
    {
        K_BGMManager.Instance.SetVolume(value);
    }
}
