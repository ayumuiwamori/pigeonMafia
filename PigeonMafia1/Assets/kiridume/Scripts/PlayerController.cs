using UnityEngine;
using UnityEngine.Rendering.Universal; // Light2Dを使うために必要
using UnityEngine.UI;  // UIコンポーネントを使用するために追加
using System.Collections;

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
    private Vector3 K_lastMoveDir = Vector3.down; // 初期向き（下向きなど）

    // 懐中電灯の向き別ローカル位置
    public Vector3 K_lightPosRight = new Vector3(0.3f, 0f, 0f);
    public Vector3 K_lightPosLeft = new Vector3(-0.3f, 0f, 0f);
    public Vector3 K_lightPosUp = new Vector3(0f, 0.3f, 0f);
    public Vector3 K_lightPosDown = new Vector3(0f, -0.3f, 0f);

    public GameObject K_BatteryLightON;  // バッテリーがあるときONのオブジェクト
    public GameObject K_BatteryLightOFF; // バッテリー切れ時ONのオブジェクト

    [Header("アイテム発見UI")]
    public GameObject detectionUI;        // Detectionオブジェクト
    private GameObject undiscoveredUI;    // Detection > Undiscovered
    private GameObject discoveryUI;       // Detection > Discovery

    // UIのTextコンポーネントを参照するための変数を追加
    public Text K_batteryText;  // バッテリー残量を表示するためのTextコンポーネント
    public Slider K_batterySlider; // バッテリー用Slider

    private Animator K_Walk;

    [Header("足音")]
    public AudioSource K_footstepAudio;   // 足音用AudioSource
    public float K_footstepInterval = 0.3f; // 鳴らす間隔
    public float K_footstepPlayTime = 0.1f; // 1回の再生時間
    private float K_footstepTimer;
    private Coroutine K_footstepCoroutine;

    [Header("懐中電灯")]
    public AudioSource K_lightSwitchAudio;
    public AudioClip K_lightOnSE;
    public AudioClip K_lightOffSE;

    [Header("バッテリー警告音")]
    public AudioSource K_batteryWarningAudio;
    public AudioClip K_batteryEmptySE;

    private bool K_hasPlayedBatteryEmptySE = false;


    private GameObject K_currentItem; // 今触れているアイテム

    Rigidbody2D rb;
    Vector2 moveInput;

    void Start()
    {
        K_currentBattery = K_maxBattery;

        rb = GetComponent<Rigidbody2D>();
        K_Walk = GetComponent<Animator>();

        if (K_footstepAudio != null)
        {
            K_footstepAudio.loop = false; // ループは使わない
            K_footstepAudio.playOnAwake = false;
        }

        if (K_lightSwitchAudio != null)
        {
            K_lightSwitchAudio.playOnAwake = false;
            K_lightSwitchAudio.loop = false;
        }

        if (K_batteryWarningAudio != null)
        {
            K_batteryWarningAudio.playOnAwake = false;
            K_batteryWarningAudio.loop = false;
        }


        if (K_flashlight != null)
        {
            K_flashlight.enabled = false; // 初期状態はOFF
        }

        if (K_batteryText != null)
        {
            K_batteryText.text = $"Battery: {K_currentBattery:F0}/{K_maxBattery}"; // 初期バッテリー残量を整数のみで表示
        }

        if (K_batterySlider != null)
        {
            K_batterySlider.maxValue = K_maxBattery;
            K_batterySlider.value = K_currentBattery;
        }

        // Detectionオブジェクトの中身を取得
        if (detectionUI != null)
        {
            undiscoveredUI = detectionUI.transform.Find("Undiscovered")?.gameObject;
            discoveryUI = detectionUI.transform.Find("Discovery")?.gameObject;

            // 初期状態
            if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
            if (discoveryUI != null) discoveryUI.SetActive(false);
        }
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (v != 0)
            moveInput = new Vector2(0, v);
        else
            moveInput = new Vector2(h, 0);

        moveInput = moveInput.normalized;

        PlayerMove();
        LightMove();
        UpdateBatteryUI();  // バッテリー残量をUIに表示

        UpdateLightDirection(K_moveDir);// 移動処理後にライト向きも更新

        UpdateFootstep(); // ← 追加

        // アイテム取得処理
        if (K_currentItem != null && Input.GetKeyDown(KeyCode.E))
        {
            GetItem(K_currentItem);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * K_moveSpeed;
    }

    void UpdateFootstep()
    {
        if (K_footstepAudio == null) return;

        // 実際に動いているか（Rigidbody基準）
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            K_footstepTimer -= Time.deltaTime;

            if (K_footstepTimer <= 0f)
            {
                // すでに再生中なら一度止める
                if (K_footstepCoroutine != null)
                {
                    StopCoroutine(K_footstepCoroutine);
                }

                K_footstepCoroutine = StartCoroutine(PlayFootstepShort());
                K_footstepTimer = K_footstepInterval;
            }
        }
        else
        {
            // 止まったら全部リセット
            K_footstepTimer = 0f;

            if (K_footstepCoroutine != null)
            {
                StopCoroutine(K_footstepCoroutine);
                K_footstepCoroutine = null;
            }

            if (K_footstepAudio.isPlaying)
            {
                K_footstepAudio.Stop();
            }
        }
    }

    IEnumerator PlayFootstepShort()
    {
        K_footstepAudio.Play();
        yield return new WaitForSeconds(K_footstepPlayTime);
        K_footstepAudio.Stop();
    }

    void PlayerMove()
    {
        K_moveDir = Vector3.zero;
        /*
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
        }*/

        // 入力方向を取得（上下左右のみ）
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 縦入力を優先（W/S）
        if (v != 0)
        {
            K_moveDir = new Vector3(0, v, 0);
        }
        else if (h != 0)
        {
            K_moveDir = new Vector3(h, 0, 0);
        }
        else
        {
            K_moveDir = Vector3.zero;
        }


        // 入力がある場合
        if (K_moveDir != Vector3.zero)
        {
            K_moveDir.Normalize();
            K_lastMoveDir = K_moveDir; // ★ 最後の向きを保存

            PlayAnimation(); // ★ アニメ再開

            // 移動アニメーション
            if (Mathf.Abs(K_moveDir.x) > Mathf.Abs(K_moveDir.y))
            {
                if (K_moveDir.x > 0)
                    K_Walk.Play("WalkRight_Player");
                else
                    K_Walk.Play("WalkLeft_Player");
            }
            else
            {
                if (K_moveDir.y > 0)
                    K_Walk.Play("WalkUp_Player");
                else
                    K_Walk.Play("WalkDown_Player");
            }

            /*transform.Translate(K_moveDir * K_moveSpeed * Time.deltaTime, Space.World);*/
            UpdateLightDirection(K_moveDir);
        }
        else
        {
            // ★ 操作していないとき：最後の方向のIdle
            StopAnimation();
            UpdateLightDirection(K_lastMoveDir);
        }


        /*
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
        }*/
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

                    // スイッチ音
                    if (K_lightSwitchAudio != null)
                    {
                        if (K_isFlashlightOn && K_lightOnSE != null)
                            K_lightSwitchAudio.PlayOneShot(K_lightOnSE);
                        else if (!K_isFlashlightOn && K_lightOffSE != null)
                            K_lightSwitchAudio.PlayOneShot(K_lightOffSE);
                    }

                    // OFFになったらライトオブジェクトを切り替え
                    if (!K_isFlashlightOn)
                    {
                        if (K_BatteryLightON != null) K_BatteryLightON.SetActive(false);
                        if (K_BatteryLightOFF != null) K_BatteryLightOFF.SetActive(true);
                    }
                    else
                    {
                        if (K_BatteryLightON != null) K_BatteryLightON.SetActive(true);
                        if (K_BatteryLightOFF != null) K_BatteryLightOFF.SetActive(false);
                    }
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

                // バッテリー0警告音（1回だけ）
                if (!K_hasPlayedBatteryEmptySE)
                {
                    if (K_batteryWarningAudio != null && K_batteryEmptySE != null)
                    {
                        K_batteryWarningAudio.PlayOneShot(K_batteryEmptySE);
                    }
                    K_hasPlayedBatteryEmptySE = true;
                }

                K_isFlashlightOn = false;
                K_flashlight.enabled = false;

                // バッテリー切れOFF音
                if (K_lightSwitchAudio != null && K_lightOffSE != null)
                {
                    K_lightSwitchAudio.PlayOneShot(K_lightOffSE);
                }

                // バッテリーOFFにしたタイミングでライトオブジェクトを切り替え
                if (K_BatteryLightON != null) K_BatteryLightON.SetActive(false);
                if (K_BatteryLightOFF != null) K_BatteryLightOFF.SetActive(true);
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
        Vector3 pos = Vector3.zero;

        // 方向判定
        // 横方向
        if (Mathf.Abs(moveDir.x) > Mathf.Abs(moveDir.y))
        {
            if (moveDir.x > 0)
            {
                angle = 0f;
                pos = K_lightPosRight;
            }
            else
            {
                angle = 180f;
                pos = K_lightPosLeft;
            }
        }
        // 縦方向
        else
        {
            if (moveDir.y > 0)
            {
                angle = 90f;
                pos = K_lightPosUp;
            }
            else
            {
                angle = 270f;
                pos = K_lightPosDown;
            }
        }

        // 回転
        K_flashlight.transform.localEulerAngles = new Vector3(0, 0, angle - 90f);
        // 位置変更
        K_flashlight.transform.localPosition = pos;
    }


    void PlayIdleAnimation(Vector3 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
                K_Walk.Play("IdleRight_Player");
            else
                K_Walk.Play("IdleLeft_Player");
        }
        else
        {
            if (dir.y > 0)
                K_Walk.Play("IdleUp_Player");
            else
                K_Walk.Play("IdleDown_Player");
        }
    }

    void StopAnimation()
    {
        K_Walk.speed = 0f;   // アニメ停止
    }

    void PlayAnimation()
    {
        K_Walk.speed = 1f;   // アニメ再開
    }

    public void RechargeBattery(float K_amount)
    {
        K_currentBattery = Mathf.Min(K_currentBattery + K_amount, K_maxBattery);
        Debug.Log($"電池を拾った！ 残量： {K_currentBattery:F0}/{K_maxBattery}");
    }

    // バッテリー残量をUIに更新するメソッド
    void UpdateBatteryUI()
    {
        if (K_batteryText != null)
        {
            // 基本表示
            K_batteryText.text = $"{K_currentBattery:F0}/{K_maxBattery}％";

            // バッテリー 10 以下 → 赤 & 警告強
            if (K_currentBattery == 0f)
            {
                K_batteryText.color = new Color(1f, 0.4f, 0.4f, 1f);
                /*K_batteryText.text += "  <バッテリー切れ>";*/
            }
            // バッテリー 20 以下 → 黄 & 警告弱
            else if (K_currentBattery <= 40f)
            {
                K_batteryText.color = new Color(0.9f, 0.9f, 0.4f, 1f);
                /*K_batteryText.text += "  <注意>";*/
            }
            // 通常
            else
            {
                K_batteryText.color = new Color(0.6f, 0.9f, 0.5f, 1f);
            }
        }

        // Slider更新
        if (K_batterySlider != null)
        {
            K_batterySlider.value = K_currentBattery;
        }
    }

    void GetItem(GameObject item)
    {
        Debug.Log("アイテムAを入手！");

        // ヒント非表示
        item.GetComponent<ItemHint>()?.HideHint();

        // アイテムを消す
        Destroy(item);

        // UI戻す
        if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
        if (discoveryUI != null) discoveryUI.SetActive(false);

        K_currentItem = null;

        // ここで将来：インベントリに追加など
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            K_currentItem = other.gameObject;

            other.GetComponent<ItemHint>()?.ShowHint();

            // DetectionのUI切り替え
            if (undiscoveredUI != null) undiscoveredUI.SetActive(false);
            if (discoveryUI != null) discoveryUI.SetActive(true);
        }

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("戦闘開始！");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            if (K_currentItem == other.gameObject) K_currentItem = null;

            other.GetComponent<ItemHint>()?.HideHint();

            // DetectionのUI切り替えを元に戻す
            if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
            if (discoveryUI != null) discoveryUI.SetActive(false);
        }
    }
}
