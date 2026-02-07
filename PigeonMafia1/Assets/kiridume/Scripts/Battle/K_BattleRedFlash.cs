using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class K_BattleRedFlash : MonoBehaviour
{
    [SerializeField] Image redImage;

    [Header("ì_ñ≈ê›íË")]
    [SerializeField] float maxAlpha = 0.35f;
    [SerializeField] float flashDuration = 0.8f;

    Tween flashTween;

    void Awake()
    {
        if (redImage != null)
        {
            var c = redImage.color;
            c.a = 0f;
            redImage.color = c;
        }
    }

    public void Play()
    {
        if (redImage == null) return;

        flashTween?.Kill();

        flashTween = redImage
            .DOFade(maxAlpha, flashDuration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true); // Åö Time.timeScale = 0 Ç≈Ç‡ìÆÇ≠
    }

    public void Stop()
    {
        flashTween?.Kill();

        if (redImage != null)
        {
            var c = redImage.color;
            c.a = 0f;
            redImage.color = c;
        }
    }
}
