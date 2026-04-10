using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // ライト関連
    public Light2D K_flashlight; // 懐中電灯
    private bool K_isFlashlightOn = false; // ON/OFF状態

    // 移動関連
    public float K_moveSpeed = 2f; // 移動速度

    // バッテリー関連
    public float K_maxBattery = 100f; // 最大バッテリー
    public float K_batteryDrainRate = 5f; // 消費速度
    public float K_batteryRechargeRate = 2f; // 回復速度
    private float K_currentBattery; // 現在のバッテリー

    private Vector3 K_moveDir; // 現在の移動方向
    private Vector3 K_lastMoveDir = Vector3.down; // 最後に動いた方向

    // ライトの位置（方向ごと）
    public Vector3 K_lightPosRight = new Vector3(0.3f, 0f, 0f);
    public Vector3 K_lightPosLeft = new Vector3(-0.3f, 0f, 0f);
    public Vector3 K_lightPosUp = new Vector3(0f, 0.3f, 0f);
    public Vector3 K_lightPosDown = new Vector3(0f, -0.3f, 0f);

    // バッテリーUI用のライト表示
    public GameObject K_BatteryLightON;
    public GameObject K_BatteryLightOFF;

    [Header("探索用UI")]
    public GameObject detectionUI;
    private GameObject undiscoveredUI; // 未発見表示
    private GameObject discoveryUI; // 発見表示

    public Text K_batteryText;
    public Slider K_batterySlider;

    private Animator K_Walk;

    [Header("足音")]
    public float K_footstepInterval = 0.3f; // 足音間隔
    public float K_footstepPlayTime = 0.1f;
    private float K_footstepTimer;
    private Coroutine K_footstepCoroutine;

    private bool K_hasPlayedBatteryEmptySE = false; // バッテリー切れSE再生防止

    bool isControlLocked = false; // 操作ロック状態

    [Header("バッテリー警告UI")]
    [SerializeField] GameObject lowBatteryCanvas;
    [SerializeField] Text lowBatteryText;
    [SerializeField] float lowBatteryThreshold = 20f; // 何％以下で出すか
    [SerializeField] float lowBatteryDisplayTime = 3f;
    [SerializeField] string EmptyText = "バッテリーが切れた…";
    [SerializeField] string LowText = "バッテリーが少なくなってきた";

    private bool hasShownLowBatteryWarning = false;
    private bool hasShownBatteryEmptyWarning = false;
    private Coroutine lowBatteryCoroutine;

    [Header("インタラクションUI")]
    [SerializeField] GameObject interactionUI; // 頭上テキストCanvas

    private int interactionCount = 0; // インタラクト対象数

    Rigidbody2D rb;
    Vector2 moveInput;

    void Start()
    {
        // セーブデータから位置復元
        if (K_GameManager.Instance != null && K_GameManager.Instance.hasSavedPlayerPosition)
        {
            transform.position = K_GameManager.Instance.savedPlayerPosition;
        }

        // バッテリー復元
        if (K_GameManager.Instance != null && K_GameManager.Instance.hasSavedBattery)
        {
            K_currentBattery = K_GameManager.Instance.savedBattery;

            // 1回使ったら戻す
            K_GameManager.Instance.hasSavedBattery = false;
        }
        else
        {
            K_currentBattery = K_maxBattery;
        }

        // 警告UI非表示
        if (lowBatteryCanvas != null)
            lowBatteryCanvas.SetActive(false);

        rb = GetComponent<Rigidbody2D>();
        K_Walk = GetComponent<Animator>();

        // ライト初期OFF
        if (K_flashlight != null)
        {
            K_flashlight.enabled = false;
        }

        // バッテリーUI初期化
        if (K_batteryText != null)
        {
            K_batteryText.text = $"Battery: {K_currentBattery:F0}/{K_maxBattery}";
        }

        if (K_batterySlider != null)
        {
            K_batterySlider.maxValue = K_maxBattery;
            K_batterySlider.value = K_currentBattery;
        }

        // 探索UI初期化
        if (detectionUI != null)
        {
            undiscoveredUI = detectionUI.transform.Find("Undiscovered")?.gameObject;
            discoveryUI = detectionUI.transform.Find("Discovery")?.gameObject;

            if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
            if (discoveryUI != null) discoveryUI.SetActive(false);
        }
    }

    void Update()
    {
        // 操作ロック中は何もしない
        if (isControlLocked)
        {
            // 移動・入力を完全停止
            moveInput = Vector2.zero;
            UpdateFootstep(); // 足音止めるため
            return;
        }

        // 入力取得（上下移動優先）
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (v != 0)
            moveInput = new Vector2(0, v);
        else
            moveInput = new Vector2(h, 0);

        moveInput = moveInput.normalized;

        // 移動＆アニメーション
        PlayerMove();
        // ライト制御
        LightMove();
        // UI更新
        UpdateBatteryUI();
        // ライト方向
        UpdateLightDirection(K_moveDir);
        // 足音
        UpdateFootstep();

        // 所持アイテム表示
        if (Input.GetKeyDown(KeyCode.T))
        {
            ShowOwnedItems();
        }

        // 警告チェック
        CheckBatteryWarnings();
    }

    void FixedUpdate()
    {
        if (isControlLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Rigidbodyで移動
        rb.linearVelocity = moveInput * K_moveSpeed;
    }

    void UpdateFootstep()
    {
        // 移動しているか判定
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            K_footstepTimer -= Time.deltaTime;

            if (K_footstepTimer <= 0f)
            {
                // 足音SE
                SEManager.Instance.PlayFootstep();
                K_footstepTimer = K_footstepInterval;
            }
        }
        else
        {
            // 停止時は足音止める
            K_footstepTimer = 0f;
            SEManager.Instance.StopFootstep();
        }
    }

    void PlayerMove()
    {
        K_moveDir = Vector3.zero;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 4方向移動（上下移動優先）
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


        if (K_moveDir != Vector3.zero)
        {
            K_moveDir.Normalize();
            K_lastMoveDir = K_moveDir;

            PlayAnimation(); // アニメ再生

            // 方向ごとのアニメ切り替え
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

            UpdateLightDirection(K_moveDir);
        }
        else
        {
            // 停止時
            StopAnimation();
            UpdateLightDirection(K_lastMoveDir);
        }
    }

    public void SetControlLock(bool lockState)
    {
        isControlLocked = lockState;

        if (lockState)
        {
            rb.linearVelocity = Vector2.zero;
            StopAnimation();
            SEManager.Instance.StopFootstep();
        }
    }

    void LightMove()
    {
        // 右クリックでライトON/OFF
        if (Input.GetMouseButtonDown(1))
        {
            if (K_flashlight != null)
            {
                if (K_currentBattery > 0f)
                {
                    K_isFlashlightOn = !K_isFlashlightOn;
                    K_flashlight.enabled = K_isFlashlightOn;

                    // SE再生
                    if (K_isFlashlightOn)
                    {
                        SEManager.Instance.Play(SEType.FlashlightOn);
                    }
                    else
                    {
                        SEManager.Instance.Play(SEType.FlashlightOff);
                    }

                    // UI切り替え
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

        // ライトON中はバッテリー消費
        if (K_isFlashlightOn)
        {
            K_currentBattery -= K_batteryDrainRate * Time.deltaTime;

            if (K_currentBattery <= 0f)
            {
                K_currentBattery = 0f;

                // 一度だけSE
                if (!K_hasPlayedBatteryEmptySE)
                {
                    SEManager.Instance.Play(SEType.BatteryEmpty, 0.2f);
                    K_hasPlayedBatteryEmptySE = true;
                }

                // 強制OFF
                K_isFlashlightOn = false;
                K_flashlight.enabled = false;

                if (K_BatteryLightON != null) K_BatteryLightON.SetActive(false);
                if (K_BatteryLightOFF != null) K_BatteryLightOFF.SetActive(true);
            }
        }
        if (K_flashlight != null)
        {
            float intensity = Mathf.Lerp(0.2f, 30f, K_currentBattery / K_maxBattery);
            K_flashlight.intensity = intensity;
        }
    }

    void UpdateLightDirection(Vector3 moveDir)
    {
        if (K_flashlight == null) return;
        if (moveDir == Vector3.zero) return;

        float angle = 0f;
        Vector3 pos = Vector3.zero;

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

        K_flashlight.transform.localEulerAngles = new Vector3(0, 0, angle - 90f);
        K_flashlight.transform.localPosition = pos;
    }

    public float GetCurrentBattery()
    {
        return K_currentBattery;
    }

    void CheckBatteryWarnings()
    {
        // まず0％を優先
        if (K_currentBattery <= 0f && !hasShownBatteryEmptyWarning)
        {
            hasShownBatteryEmptyWarning = true;
            hasShownLowBatteryWarning = true; // 低下警告も止める

            ShowBatteryMessage(EmptyText);
            return;
        }

        // 次に低下警告
        if (K_currentBattery <= lowBatteryThreshold && !hasShownLowBatteryWarning)
        {
            hasShownLowBatteryWarning = true;
            ShowBatteryMessage(LowText);
        }
    }

    void ShowBatteryMessage(string message)
    {
        // テキスト表示
        if (lowBatteryText != null)
            lowBatteryText.text = message;

        // UI表示
        if (lowBatteryCanvas != null)
            lowBatteryCanvas.SetActive(true);

        // 既存コルーチン停止
        if (lowBatteryCoroutine != null)
            StopCoroutine(lowBatteryCoroutine);

        // 一定時間後に消す
        lowBatteryCoroutine = StartCoroutine(HideLowBatteryAfterTime());
    }

    void StopAnimation()
    {
        K_Walk.speed = 0f;
    }

    void PlayAnimation()
    {
        K_Walk.speed = 1f;
    }

    public void RechargeBattery(float K_amount)
    {
        K_currentBattery = Mathf.Min(K_currentBattery + K_amount, K_maxBattery);

        if (K_currentBattery > lowBatteryThreshold)
        {
            hasShownLowBatteryWarning = false;
            hasShownBatteryEmptyWarning = false;
        }
    }

    void UpdateBatteryUI()
    {
        if (K_batteryText != null)
        {
            K_batteryText.text = $"{K_currentBattery:F0}/{K_maxBattery}%";

            if (K_currentBattery == 0f)
            {
                K_batteryText.color = new Color(1f, 0.4f, 0.4f, 1f);
            }
            else if (K_currentBattery <= 30f)
            {
                K_batteryText.color = new Color(0.9f, 0.9f, 0.4f, 1f);
            }
            else
            {
                K_batteryText.color = new Color(0.6f, 0.9f, 0.5f, 1f);
            }
        }

        if (K_batterySlider != null)
        {
            K_batterySlider.value = K_currentBattery;
        }
    }

    public void AddInteraction()
    {
        interactionCount++;
        UpdateInteractionUI();
    }

    public void RemoveInteraction()
    {
        interactionCount = Mathf.Max(0, interactionCount - 1);
        UpdateInteractionUI();
    }

    public void ForceUpdateInteractionUI()
    {
        UpdateInteractionUI();
    }

    void UpdateInteractionUI()
    {
        Debug.Log("IsOpen: " + K_NotesClick.isOpened);

        // ノートが開いているなら常に非表示
        if (K_NotesClick.isOpened)
        {
            interactionUI.SetActive(false);
            return;
        }

        interactionUI.SetActive(interactionCount > 0);
    }

    void ShowOwnedItems()
    {
        if (OwnedItemsData.Instance.OwnedItems.Count == 0)
        {
            Debug.Log("所持アイテムがありません");
            return;
        }


        foreach (var item in OwnedItemsData.Instance.OwnedItems)
        {
            Debug.Log($"{item.Type}: {item.Number}個");
        }

    }

    IEnumerator HideLowBatteryAfterTime()
    {
        yield return new WaitForSeconds(lowBatteryDisplayTime);

        if (lowBatteryCanvas != null)
            lowBatteryCanvas.SetActive(false);

        lowBatteryCoroutine = null;
    }
}
