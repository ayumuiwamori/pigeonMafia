using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public Light2D K_flashlight;
    private bool K_isFlashlightOn = false;

    public float K_moveSpeed = 2f;

    public float K_maxBattery = 100f;
    public float K_batteryDrainRate = 5f;
    public float K_batteryRechargeRate = 2f;
    private float K_currentBattery;

    private Vector3 K_moveDir;
    private Vector3 K_lastMoveDir = Vector3.down;

    public Vector3 K_lightPosRight = new Vector3(0.3f, 0f, 0f);
    public Vector3 K_lightPosLeft = new Vector3(-0.3f, 0f, 0f);
    public Vector3 K_lightPosUp = new Vector3(0f, 0.3f, 0f);
    public Vector3 K_lightPosDown = new Vector3(0f, -0.3f, 0f);

    public GameObject K_BatteryLightON;
    public GameObject K_BatteryLightOFF;

    [Header("�A�C�e������UI")]
    public GameObject detectionUI;
    private GameObject undiscoveredUI;
    private GameObject discoveryUI;

    public Text K_batteryText;
    public Slider K_batterySlider;

    private Animator K_Walk;

    [Header("����")]
    public float K_footstepInterval = 0.3f;
    public float K_footstepPlayTime = 0.1f;
    private float K_footstepTimer;
    private Coroutine K_footstepCoroutine;

    private bool K_hasPlayedBatteryEmptySE = false;

    bool isControlLocked = false;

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

    private int interactionCount = 0;

    Rigidbody2D rb;
    Vector2 moveInput;

    void Start()
    {
        if (K_GameManager.Instance != null && K_GameManager.Instance.hasSavedPlayerPosition)
        {
            transform.position = K_GameManager.Instance.savedPlayerPosition;
        }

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

        if (lowBatteryCanvas != null)
            lowBatteryCanvas.SetActive(false);

        rb = GetComponent<Rigidbody2D>();
        K_Walk = GetComponent<Animator>();

        if (K_flashlight != null)
        {
            K_flashlight.enabled = false;
        }

        if (K_batteryText != null)
        {
            K_batteryText.text = $"Battery: {K_currentBattery:F0}/{K_maxBattery}";
        }

        if (K_batterySlider != null)
        {
            K_batterySlider.maxValue = K_maxBattery;
            K_batterySlider.value = K_currentBattery;
        }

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
        if (isControlLocked)
        {
            // 移動・入力を完全停止
            moveInput = Vector2.zero;
            UpdateFootstep(); // 足音止めるため
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if (v != 0)
            moveInput = new Vector2(0, v);
        else
            moveInput = new Vector2(h, 0);

        moveInput = moveInput.normalized;

        PlayerMove();
        LightMove();
        UpdateBatteryUI();

        UpdateLightDirection(K_moveDir);

        UpdateFootstep();
        if (Input.GetKeyDown(KeyCode.T))
        {
            ShowOwnedItems();
        }

        CheckBatteryWarnings();
    }

    void FixedUpdate()
    {
        if (isControlLocked)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * K_moveSpeed;
    }

    void UpdateFootstep()
    {
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            K_footstepTimer -= Time.deltaTime;

            if (K_footstepTimer <= 0f)
            {
                // ここで足音SE
                SEManager.Instance.PlayFootstep();
                K_footstepTimer = K_footstepInterval;
            }
        }
        else
        {
            K_footstepTimer = 0f;
            SEManager.Instance.StopFootstep();
        }
    }

    void PlayerMove()
    {
        K_moveDir = Vector3.zero;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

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

            PlayAnimation();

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
        if (Input.GetMouseButtonDown(1))
        {
            if (K_flashlight != null)
            {
                if (K_currentBattery > 0f)
                {
                    K_isFlashlightOn = !K_isFlashlightOn;
                    K_flashlight.enabled = K_isFlashlightOn;

                    if (K_isFlashlightOn)
                    {
                        SEManager.Instance.Play(SEType.FlashlightOn);
                    }
                    else
                    {
                        SEManager.Instance.Play(SEType.FlashlightOff);
                    }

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
        if (K_isFlashlightOn)
        {
            K_currentBattery -= K_batteryDrainRate * Time.deltaTime;
            if (K_currentBattery <= 0f)
            {
                K_currentBattery = 0f;

                if (!K_hasPlayedBatteryEmptySE)
                {
                    SEManager.Instance.Play(SEType.BatteryEmpty, 0.2f);
                    K_hasPlayedBatteryEmptySE = true;
                }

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
        if (lowBatteryText != null)
            lowBatteryText.text = message;

        if (lowBatteryCanvas != null)
            lowBatteryCanvas.SetActive(true);

        if (lowBatteryCoroutine != null)
            StopCoroutine(lowBatteryCoroutine);

        lowBatteryCoroutine = StartCoroutine(HideLowBatteryAfterTime());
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
            //if (interactionUI != null)
            interactionUI.SetActive(false);
            return;
        }
        interactionUI.SetActive(interactionCount > 0);
        /*if (interactionUI != null)
            interactionUI.SetActive(interactionCount > 0);*/
    }

    void GetItem(GameObject item)
    {
        Destroy(item);

        if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
        if (discoveryUI != null) discoveryUI.SetActive(false);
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
