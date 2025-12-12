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

    private Vector3 K_moveDir; // プレイヤーの現在の移動方向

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
                            
        UpdateLightDirection(K_moveDir);// 移動処理後にライト向きも更新
    }

    void PlayerMove()
    {
        K_moveDir = Vector3.zero;

        // 入力方向を取得
        if (Input.GetKey(KeyCode.W))
        {
            K_moveDir += Vector3.up;
        }
        if (Input.GetKey(KeyCode.S))
        {
            K_moveDir += Vector3.down;
        }
        if (Input.GetKey(KeyCode.A))
        {
            K_moveDir += Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            K_moveDir += Vector3.right;
        }

        // アニメーション制御（方法B）
        if (K_moveDir == Vector3.zero)
        {
            K_Walk.Play("Idle_Player");
        }
        else
        {
            // 方向判定 → Animator.Play
            if (Mathf.Abs(K_moveDir.x) > Mathf.Abs(K_moveDir.y))
            {
                // 横方向
                if (K_moveDir.x > 0)
                    K_Walk.Play("WalkRight_Player");
                else
                    K_Walk.Play("WalkLeft_Player");
            }
            else
            {
                // 縦方向
                if (K_moveDir.y > 0)
                    K_Walk.Play("WalkUp_Player");
                else
                    K_Walk.Play("WalkDown_Player");
            }

            // 移動処理
            K_moveDir.Normalize();
            transform.Translate(K_moveDir * K_moveSpeed * Time.deltaTime, Space.World);

            // ←ここでライト向きを更新
            UpdateLightDirection(K_moveDir);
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

    void UpdateLightDirection(Vector3 moveDir)
    {
        if (K_flashlight == null) return;

        if (moveDir == Vector3.zero) return; // 移動していないときは回転させない

        float angle = 0f;

        // 方向判定
        if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
        {
            // 横
            angle = moveDir.x > 0 ? 0f : 180f;
        }
        else
        {
            // 縦
            angle = moveDir.y > 0 ? 90f : 270f;
        }

        K_flashlight.transform.localEulerAngles = new Vector3(0, 0, angle - 90);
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

    private Vector3 lastPosition;

    void LateUpdate()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.1f, LayerMask.GetMask("Wall"));
        if (hit != null)
        {
            transform.position = lastPosition;
        }

        lastPosition = transform.position;
    }


}
