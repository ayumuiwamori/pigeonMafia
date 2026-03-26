using UnityEngine;

public class K_CameraFollow : MonoBehaviour
{
    // 追従対象
    public Transform target;       // プレイヤーを設定
    // カメラの動き設定
    public float smoothSpeed = 0.125f;  // カメラの追従スムーズ度（小さいほどゆっくり追従）
    public Vector3 offset;         // カメラのオフセット（Zを-10とか）

    // フレームの最後に実行（カメラ向き）
    void LateUpdate()
    {
        // ターゲットが未設定なら処理しない
        if (target == null) return;

        // ターゲットの位置 + オフセット = カメラの理想位置
        Vector3 desiredPosition = target.position + offset;
        // 現在位置 → 目標位置へ徐々に近づける
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // カメラ位置更新
        transform.position = smoothedPosition;
    }
}
