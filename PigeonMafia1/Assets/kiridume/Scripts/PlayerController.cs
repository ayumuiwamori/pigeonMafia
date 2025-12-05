using UnityEngine;
using UnityEngine.Rendering.Universal; // Light2Dを使うために必要
using UnityEngine.UI;  // UIコンポーネントを使用するために追加

public class PlayerController : MonoBehaviour
{
    public Light2D K_flashlight; // 懐中電灯用のLightコンポーネントをInspectorで設定
    private bool K_isFlashlightOn = false;

    public float K_moveSpeed = 2f; // 移動速度

    public float K_maxBattery = 100f;     // 最大バッテリー量
    public float K_batteryDrainRate = 5f; // 秒あたりの減少量
    public float K_batteryRechargeRate = 2f; // 秒あたりの回復量
    private float K_currentBattery;

    // UIのTextコンポーネントを参照するための変数を追加
    public Text K_batteryText;  // バッテリー残量を表示するためのTextコンポーネント

    private Animator K_Walk;

    void Start()
    {
        K_currentBattery = K_maxBattery;

        K_Walk=GetComponent<Animator>();

        if (K_flashlight != null)
        {
            K_flashlight.enabled = false; // 初期状態はOFF
        }

        if (K_batteryText != null)
        {
            K_batteryText.text = $"Battery: {K_currentBattery:F0}/{K_maxBattery}"; // 初期バッテリー残量を整数のみで表示
        }
    }

    void Update()
    {
        PlayerMove();
        LightMove();
        
        UpdateBatteryUI();  // バッテリー残量をUIに表示
    }
    void PlayerMove()
    {
        Vector3 moveDir = Vector3.zero;
        // 入力方向を取得
        if (Input.GetKey(KeyCode.W))
        {
            moveDir += Vector3.up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveDir += Vector3.down;
        }
        if (Input.GetKey(KeyCode.A))
        {
            moveDir += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveDir += Vector3.right;
        }

        // アニメーション用パラメータ設定
        Vector2 animDir = new Vector2(moveDir.x, moveDir.y);

        if (animDir.sqrMagnitude > 1)
            animDir.Normalize();  // 斜めの時に 1.4 → 1 の補正

        K_Walk.SetFloat("MoveX", animDir.x);
        K_Walk.SetFloat("MoveY", animDir.y);
        K_Walk.SetBool("IsMoving", animDir.sqrMagnitude > 0.01f);

        // 移動
        if (moveDir != Vector3.zero)
        {
            moveDir.Normalize();
            transform.Translate(moveDir * K_moveSpeed * Time.deltaTime, Space.World);

            // 向きを移動方向に合わせる
            float angle = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
            // ↑ スプライトの「上」が前なら -90f。右が前なら 0f にする。
        }
    }

    void LightMove()
    {
        // 懐中電灯ON/OFF切り替え（右クリック）
        if (Input.GetMouseButtonDown(1))
        {
            if (K_flashlight != null)
            {
                // バッテリーが残っている時のみON可能
                if (K_currentBattery > 0f)
                {
                    K_isFlashlightOn = !K_isFlashlightOn;
                    K_flashlight.enabled = K_isFlashlightOn;
                }
            }
        }
        // バッテリー減少処理
        if (K_isFlashlightOn)
        {
            K_currentBattery -= K_batteryDrainRate * Time.deltaTime;
            if (K_currentBattery <= 0f)
            {
                K_currentBattery = 0f;
                K_isFlashlightOn = false;
                K_flashlight.enabled = false;
                Debug.Log("バッテリー切れ！");
            }
        }
        // バッテリー残量に応じて明るさを変化させる
        if (K_flashlight != null)
        {
            float intensity = Mathf.Lerp(0.2f, 5f, K_currentBattery / K_maxBattery);
            K_flashlight.intensity = intensity;
        }
    }

    public void RechargeBattery(float K_amount)
    {
        K_currentBattery = Mathf.Min(K_currentBattery + K_amount, K_maxBattery);
        Debug.Log($"電池を拾った！ 残量: {K_currentBattery:F0}/{K_maxBattery}");
    }

    // バッテリー残量をUIに更新するメソッド
    void UpdateBatteryUI()
    {
        if (K_batteryText != null)
        {
            // 基本表示
            K_batteryText.text = $"電源: {K_currentBattery:F0}/{K_maxBattery}％";

            // バッテリー 10 以下 → 赤 & 警告強
            if (K_currentBattery == 0f)
            {
                K_batteryText.color = Color.red;
                K_batteryText.text += "  <バッテリー切れ>";
            }
            // バッテリー 20 以下 → 黄 & 警告弱
            else if (K_currentBattery <= 20f)
            {
                K_batteryText.color = Color.yellow;
                K_batteryText.text += "  <注意>";
            }
            // 通常
            else
            {
                K_batteryText.color = Color.green;
            }
        }
    }
}
