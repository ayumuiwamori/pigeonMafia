using UnityEngine;
using UnityEngine.Rendering.Universal; // Light2D���g�����߂ɕK�v
using UnityEngine.UI;  // UI�R���|�[�l���g���g�p���邽�߂ɒǉ�
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public Light2D K_flashlight; // �����d���p��Light�R���|�[�l���g��Inspector�Őݒ�
    private bool K_isFlashlightOn = false;

    public float K_moveSpeed = 2f; // �ړ����x

    public float K_maxBattery = 100f;     // �ő�o�b�e���[��
    public float K_batteryDrainRate = 5f; // �b������̌�����
    public float K_batteryRechargeRate = 2f; // �b������̉񕜗�
    private float K_currentBattery;

    private Vector3 K_moveDir; // �v���C���[�̌��݂̈ړ�����
    private Vector3 K_lastMoveDir = Vector3.down; // ���������i�������Ȃǁj

    // �����d���̌����ʃ��[�J���ʒu
    public Vector3 K_lightPosRight = new Vector3(0.3f, 0f, 0f);
    public Vector3 K_lightPosLeft = new Vector3(-0.3f, 0f, 0f);
    public Vector3 K_lightPosUp = new Vector3(0f, 0.3f, 0f);
    public Vector3 K_lightPosDown = new Vector3(0f, -0.3f, 0f);

    public GameObject K_BatteryLightON;  // �o�b�e���[������Ƃ�ON�̃I�u�W�F�N�g
    public GameObject K_BatteryLightOFF; // �o�b�e���[�؂ꎞON�̃I�u�W�F�N�g

    [Header("�A�C�e������UI")]
    public GameObject detectionUI;        // Detection�I�u�W�F�N�g
    private GameObject undiscoveredUI;    // Detection > Undiscovered
    private GameObject discoveryUI;       // Detection > Discovery

    // UI��Text�R���|�[�l���g���Q�Ƃ��邽�߂̕ϐ���ǉ�
    public Text K_batteryText;  // �o�b�e���[�c�ʂ�\�����邽�߂�Text�R���|�[�l���g
    public Slider K_batterySlider; // �o�b�e���[�pSlider

    private Animator K_Walk;

    [Header("����")]
    public AudioSource K_footstepAudio;   // �����pAudioSource
    public float K_footstepInterval = 0.3f; // �炷�Ԋu
    public float K_footstepPlayTime = 0.1f; // 1��̍Đ�����
    private float K_footstepTimer;
    private Coroutine K_footstepCoroutine;

    [Header("�����d��")]
    public AudioSource K_lightSwitchAudio;
    public AudioClip K_lightOnSE;
    public AudioClip K_lightOffSE;

    [Header("�o�b�e���[�x����")]
    public AudioSource K_batteryWarningAudio;
    public AudioClip K_batteryEmptySE;

    private bool K_hasPlayedBatteryEmptySE = false;

    /*
    private GameObject K_currentItem; // ���G��Ă���A�C�e��

    private ItemHint currentItem;*/

    Rigidbody2D rb;
    Vector2 moveInput;

    void Start()
    {
        K_currentBattery = K_maxBattery;

        rb = GetComponent<Rigidbody2D>();
        K_Walk = GetComponent<Animator>();

        if (K_footstepAudio != null)
        {
            K_footstepAudio.loop = false; // ���[�v�͎g��Ȃ�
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
            K_flashlight.enabled = false; // ������Ԃ�OFF
        }

        if (K_batteryText != null)
        {
            K_batteryText.text = $"Battery: {K_currentBattery:F0}/{K_maxBattery}"; // �����o�b�e���[�c�ʂ𐮐��݂̂ŕ\��
        }

        if (K_batterySlider != null)
        {
            K_batterySlider.maxValue = K_maxBattery;
            K_batterySlider.value = K_currentBattery;
        }

        // Detection�I�u�W�F�N�g�̒��g���擾
        if (detectionUI != null)
        {
            undiscoveredUI = detectionUI.transform.Find("Undiscovered")?.gameObject;
            discoveryUI = detectionUI.transform.Find("Discovery")?.gameObject;

            // �������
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
        UpdateBatteryUI();  // �o�b�e���[�c�ʂ�UI�ɕ\��

        UpdateLightDirection(K_moveDir);// �ړ�������Ƀ��C�g�������X�V

        UpdateFootstep(); // �� �ǉ�        
        if (Input.GetKeyDown(KeyCode.T)) // Tキーが押されたら所持アイテムを表示
        {
            ShowOwnedItems();
        }
                /*
        // �A�C�e���擾����
        if (K_currentItem != null && Input.GetKeyDown(KeyCode.E))
        {
            GetItem(K_currentItem);
        }

        if (currentItem != null && Input.GetKeyDown(KeyCode.E))
        {
            currentItem.Obtain();
            currentItem = null;
        }*/
        
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * K_moveSpeed;
    }

    void UpdateFootstep()
    {
        if (K_footstepAudio == null) return;

        // ���ۂɓ����Ă��邩�iRigidbody��j
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            K_footstepTimer -= Time.deltaTime;

            if (K_footstepTimer <= 0f)
            {
                // ���łɍĐ����Ȃ��x�~�߂�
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
            // �~�܂�����S�����Z�b�g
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
        // ���͕������擾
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

        // ���͕������擾�i�㉺���E�̂݁j
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // �c���͂�D��iW/S�j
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


        // ���͂�����ꍇ
        if (K_moveDir != Vector3.zero)
        {
            K_moveDir.Normalize();
            K_lastMoveDir = K_moveDir; // �� �Ō�̌�����ۑ�

            PlayAnimation(); // �� �A�j���ĊJ

            // �ړ��A�j���[�V����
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
            // �� ���삵�Ă��Ȃ��Ƃ��F�Ō�̕�����Idle
            StopAnimation();
            UpdateLightDirection(K_lastMoveDir);
        }


        /*
        // �A�j���[�V��������i���@B�j
        if (K_moveDir == Vector3.zero)
        {
            K_Walk.Play("Idle_Player");
        }
        else
        {
            // �������� �� Animator.Play
            if (Mathf.Abs(K_moveDir.x) > Mathf.Abs(K_moveDir.y))
            {
                // ������
                if (K_moveDir.x > 0)
                    K_Walk.Play("WalkRight_Player");
                else
                    K_Walk.Play("WalkLeft_Player");
            }
            else
            {
                // �c����
                if (K_moveDir.y > 0)
                    K_Walk.Play("WalkUp_Player");
                else
                    K_Walk.Play("WalkDown_Player");
            }

            // �ړ�����
            K_moveDir.Normalize();
            transform.Translate(K_moveDir * K_moveSpeed * Time.deltaTime, Space.World);

            // �������Ń��C�g�������X�V
            UpdateLightDirection(K_moveDir);
        }*/
    }

    void LightMove()
    {
        // �����d��ON/OFF�؂�ւ��i�E�N���b�N�j
        if (Input.GetMouseButtonDown(1))
        {
            if (K_flashlight != null)
            {
                // �o�b�e���[���c���Ă��鎞�̂�ON�\
                if (K_currentBattery > 0f)
                {
                    K_isFlashlightOn = !K_isFlashlightOn;
                    K_flashlight.enabled = K_isFlashlightOn;

                    // �X�C�b�`��
                    if (K_lightSwitchAudio != null)
                    {
                        if (K_isFlashlightOn && K_lightOnSE != null)
                            K_lightSwitchAudio.PlayOneShot(K_lightOnSE);
                        else if (!K_isFlashlightOn && K_lightOffSE != null)
                            K_lightSwitchAudio.PlayOneShot(K_lightOffSE);
                    }

                    // OFF�ɂȂ����烉�C�g�I�u�W�F�N�g��؂�ւ�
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
        // �o�b�e���[��������
        if (K_isFlashlightOn)
        {
            K_currentBattery -= K_batteryDrainRate * Time.deltaTime;
            if (K_currentBattery <= 0f)
            {
                K_currentBattery = 0f;

                // �o�b�e���[0�x�����i1�񂾂��j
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

                // �o�b�e���[�؂�OFF��
                if (K_lightSwitchAudio != null && K_lightOffSE != null)
                {
                    K_lightSwitchAudio.PlayOneShot(K_lightOffSE);
                }

                // �o�b�e���[OFF�ɂ����^�C�~���O�Ń��C�g�I�u�W�F�N�g��؂�ւ�
                if (K_BatteryLightON != null) K_BatteryLightON.SetActive(false);
                if (K_BatteryLightOFF != null) K_BatteryLightOFF.SetActive(true);
            }
        }
        // �o�b�e���[�c�ʂɉ����Ė��邳��ω�������
        if (K_flashlight != null)
        {
            float intensity = Mathf.Lerp(0.2f, 5f, K_currentBattery / K_maxBattery);
            K_flashlight.intensity = intensity;
        }
    }

    void UpdateLightDirection(Vector3 moveDir)
    {
        if (K_flashlight == null) return;
        if (moveDir == Vector3.zero) return; // �ړ����Ă��Ȃ��Ƃ��͉�]�����Ȃ�

        float angle = 0f;
        Vector3 pos = Vector3.zero;

        // ��������
        // ������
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
        // �c����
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

        // ��]
        K_flashlight.transform.localEulerAngles = new Vector3(0, 0, angle - 90f);
        // �ʒu�ύX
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
        K_Walk.speed = 0f;   // �A�j����~
    }

    void PlayAnimation()
    {
        K_Walk.speed = 1f;   // �A�j���ĊJ
    }

    public void RechargeBattery(float K_amount)
    {
        K_currentBattery = Mathf.Min(K_currentBattery + K_amount, K_maxBattery);
        Debug.Log($"�d�r���E�����I �c�ʁF {K_currentBattery:F0}/{K_maxBattery}");
    }

    // �o�b�e���[�c�ʂ�UI�ɍX�V���郁�\�b�h
    void UpdateBatteryUI()
    {
        if (K_batteryText != null)
        {
            // ��{�\��
            K_batteryText.text = $"{K_currentBattery:F0}/{K_maxBattery}��";

            // �o�b�e���[ 10 �ȉ� �� �� & �x����
            if (K_currentBattery == 0f)
            {
                K_batteryText.color = new Color(1f, 0.4f, 0.4f, 1f);
                /*K_batteryText.text += "  <�o�b�e���[�؂�>";*/
            }
            // �o�b�e���[ 20 �ȉ� �� �� & �x����
            else if (K_currentBattery <= 40f)
            {
                K_batteryText.color = new Color(0.9f, 0.9f, 0.4f, 1f);
                /*K_batteryText.text += "  <����>";*/
            }
            // �ʏ�
            else
            {
                K_batteryText.color = new Color(0.6f, 0.9f, 0.5f, 1f);
            }
        }

        // Slider�X�V
        if (K_batterySlider != null)
        {
            K_batterySlider.value = K_currentBattery;
        }
    }

    void GetItem(GameObject item)
    {
        Debug.Log("�A�C�e��A�����I");

        // �q���g��\��
        //item.GetComponent<ItemHint>()?.HideHint();

        // �A�C�e��������
        Destroy(item);

        // UI�߂�
        if (undiscoveredUI != null) undiscoveredUI.SetActive(true);
        if (discoveryUI != null) discoveryUI.SetActive(false);
        /*
        K_currentItem = null;*/

        // �����ŏ����F�C���x���g���ɒǉ��Ȃ�
    }
    /*
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            currentItem = other.GetComponent<ItemHint>();
            currentItem?.ShowHint();
        }

        if (other.CompareTag("Enemy"))
        {
            Debug.Log("�퓬�J�n�I");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Item"))
        {
            if (currentItem != null)
            {
                currentItem.HideHint();
                currentItem = null;
            }
        }
    }*/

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
}
