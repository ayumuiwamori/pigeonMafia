using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;

public class CompassController : MonoBehaviour
{
    void Start()
    {
        
    }

    public Transform K_player;   // プレイヤー
    public Transform K_target;   // 目的地（ターゲット）
    public RectTransform K_arrow;
    public Text K_distanceText;

    void Update()
    {
        // プレイヤー → ターゲット へのベクトル
        Vector2 direction = K_target.position - K_player.position;

        // 回転角を求める（Z軸回り）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // コンパス（矢印）の回転を更新
        K_arrow.localRotation = Quaternion.Euler(0, 0, angle + -90f);
        // ┗ Spriteによっては -90f を 0f や +90f に調整

        float distance = Vector2.Distance(K_player.position, K_target.position);
        K_distanceText.text = distance.ToString("F1") + " m";
    }
}
