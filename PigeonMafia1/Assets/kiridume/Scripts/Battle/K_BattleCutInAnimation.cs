using UnityEngine;
using DG.Tweening;
using System;

[Serializable]
public class TapeSetting
{
    public RectTransform rect;

    [Header("移動")]
    public Vector2 startOffset;   // 開始位置オフセット（画面外）
    public Vector2 endPosition;   // 停止位置（通常は 0,0 付近）

    [Header("回転")]
    public float startRotation;   // 開始角度
    public float endRotation;     // 終了角度

    [Header("速度")]
    public float moveTime = 0.5f;
}

public class K_BattleCutInAnimation : MonoBehaviour
{
    public GameObject PlayerText;

    [Header("警告音")]
    [SerializeField] AudioSource warningAudioSource;
    [SerializeField] AudioClip warningSE;

    [Header("テープ設定")]
    [SerializeField] TapeSetting[] tapes;

    [Header("敵画像（子オブジェクト）")]
    [SerializeField] K_BattleCutInEnemyImage[] enemyImages;

    [SerializeField] GameObject getTextCanvas;

    public void Play(Action onComplete)
    {
        getTextCanvas.SetActive(false);

        gameObject.SetActive(true); // 念のため表示
        PlayerText.SetActive(false);

        // カットイン開始時に警告音
        if (warningAudioSource != null && warningSE != null)
        {
            warningAudioSource.PlayOneShot(warningSE);
        }

        Sequence seq = DOTween.Sequence();

        foreach (var tape in tapes)
        {
            if (tape.rect == null) continue;

            // 初期位置
            tape.rect.anchoredPosition = tape.startOffset;
            tape.rect.localRotation = Quaternion.Euler(0, 0, tape.startRotation);

            // 移動
            seq.Join(
                tape.rect.DOAnchorPos(tape.endPosition, tape.moveTime)
                         .SetEase(Ease.OutCubic)
            );

            // 回転
            seq.Join(
                tape.rect.DOLocalRotate(
                    new Vector3(0, 0, tape.endRotation),
                    tape.moveTime
                )
            );
        }

        // TimeScale 0 でも動かす
        seq.SetUpdate(true);

        seq.OnComplete(() =>
        {
            // 演出終了 → 非表示
            gameObject.SetActive(false);

            onComplete?.Invoke();
        });
    }

    public void SetEnemyImage(string enemyId)
    {
        foreach (var img in enemyImages)
        {
            if (img == null) continue;

            bool isTarget = img.enemyId == enemyId;
            img.gameObject.SetActive(isTarget);
        }
    }
}
