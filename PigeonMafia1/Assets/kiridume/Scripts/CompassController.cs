using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;

[System.Serializable]
public class CompassTargetData
{
    public Interect.ItemType requiredItem;   // 必要なヒント
    public Transform target;                // 指す対象
}

public class CompassController : MonoBehaviour
{
    [Header("Compass Targets By Item")]
    public CompassTargetData[] compassTargets;

    public Transform K_player;   // プレイヤー
    public Transform[] K_targets;             // 複数の目的地
    public RectTransform K_arrow;
    public Text K_distanceText;

    void Update()
    {/*
        if (K_targets == null || K_targets.Length == 0) return;

        // 一番近いターゲットを探す
        Transform nearestTarget = null;

        float nearestDistance = float.MaxValue;

        foreach (Transform target in K_targets)
        {
            if (target == null) continue; // ← 超重要

            float distance = Vector2.Distance(K_player.position, target.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = target;
            }
        }

        if (nearestTarget == null) return;

        // プレイヤー → 最寄りターゲット
        Vector2 direction = nearestTarget.position - K_player.position;

        // 回転角
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 矢印を回転
        K_arrow.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        // 距離表示
        K_distanceText.text = nearestDistance.ToString("F1") + " m";*/

        if (K_player == null) return;

        Transform targetToUse = null;

        // 所持アイテムに応じてターゲット決定
        if (OwnedItemsData.Instance != null)
        {
            foreach (var data in compassTargets)
            {
                if (OwnedItemsData.Instance.HasItem(data.requiredItem))
                {
                    targetToUse = data.target;
                    //break; // 最初に一致したものを使う
                }
            }
        }

        if (targetToUse == null) return;

        Vector2 direction = targetToUse.position - K_player.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        K_arrow.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        float distance = Vector2.Distance(K_player.position, targetToUse.position);
        K_distanceText.text = distance.ToString("F1") + " m";
    }
}
