using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;

// コンパスが指す対象データ
[System.Serializable]
public class CompassTargetData
{
    public Interect.ItemType requiredItem;   // ターゲットを表示するために必要なアイテム
    public Transform target;                // 指す対象
}

public class CompassController : MonoBehaviour
{
    // アイテムごとのターゲット設定
    [Header("Compass Targets By Item")]
    public CompassTargetData[] compassTargets;

    public Transform K_player;   // プレイヤーのTransform
    public Transform[] K_targets; // 複数ターゲット（※現在未使用）
    public RectTransform K_arrow; // コンパスの矢印UI
    public Text K_distanceText;   // 距離表示テキスト

    void Update()
    {
        // プレイヤーが設定されていなければ処理しない
        if (K_player == null) return;

        // 使用するターゲット
        Transform targetToUse = null;

        // 所持アイテムに応じてターゲット決定
        if (OwnedItemsData.Instance != null)
        {
            // 設定されたターゲット一覧をループ
            foreach (var data in compassTargets)
            {
                // プレイヤーが必要アイテムを持っているかチェック
                if (OwnedItemsData.Instance.HasItem(data.requiredItem))
                {
                    // 条件を満たしたターゲットを設定
                    targetToUse = data.target;

                    //break; // 最初に一致したものを使う
                }
            }
        }

        // ターゲットが見つからなければ処理終了
        if (targetToUse == null) return;

        // プレイヤー → ターゲット方向ベクトル
        Vector2 direction = targetToUse.position - K_player.position;

        // 角度を計算（ラジアン → 度）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // UIの矢印を回転（-90度補正はスプライトの向き調整）
        K_arrow.localRotation = Quaternion.Euler(0, 0, angle - 90f);

        // 距離表示
        // プレイヤーとターゲットの距離を計算
        float distance = Vector2.Distance(K_player.position, targetToUse.position);
        // 小数点1桁で表示
        K_distanceText.text = distance.ToString("F1") + " m";
    }
}
