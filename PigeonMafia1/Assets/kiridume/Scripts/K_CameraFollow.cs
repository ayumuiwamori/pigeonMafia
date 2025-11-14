using UnityEngine;

public class K_CameraFollow : MonoBehaviour
{
    public Transform target;       // プレイヤーを設定
    public float smoothSpeed = 0.125f;  // カメラの追従スムーズ度
    public Vector3 offset;         // カメラのオフセット（Zを-10などに）

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        transform.position = smoothedPosition;
    }
}
