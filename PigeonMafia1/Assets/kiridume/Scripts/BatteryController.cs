using UnityEngine;
using UnityEngine.UI;

public class BatteryController : MonoBehaviour
{
    public float K_rechargeAmount = 30f;

    //private bool isPlayerInRange = false;

    private bool K_PlayerOnTrigger = false;
    private PlayerController player;

    [Header("Detection UI（Canvas内）")]
    public GameObject undiscoveredUI;
    public GameObject discoveryUI;

    [Header("Player側UI")]
    public GameObject getTextCanvas; // Playerの頭上UI
    [SerializeField] Text getText;   // Canvas内のText
    [SerializeField] private string TextString = "なにか落ちている";

    [Header("ユニークID")]
    public string objectId;

    [Header("メッセージUI")]
    [SerializeField] ItemGetMessageUI messageUI;

    void Start()
    {
        // すでに消えているなら即削除
        if (K_GameManager.Instance.destroyedObjectIds.Contains(objectId))
        {
            Destroy(gameObject);
        }

        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);

        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
    }

    void Update()
    {/*
        if (getTextCanvas != null)
        {
            if (isPlayerInRange && !K_NotesClick.isOpened)
                getTextCanvas.SetActive(true);
            else
                getTextCanvas.SetActive(false);
        }*/

        if (K_PlayerOnTrigger && Input.GetKeyDown(KeyCode.E))
        {
            if (player != null && messageUI != null)
            {
                K_PlayerOnTrigger = false;

                player.SetControlLock(true);

                player.RechargeBattery(K_rechargeAmount);

                SEManager.Instance.Play(SEType.BatteryGet, 0.2f);

                K_GameManager.Instance.destroyedObjectIds.Add(objectId);

                messageUI.ShowMessage(
            new string[] { "バッテリーを拾いました" },
            () =>
            {
                player.SetControlLock(false);
                Destroy(gameObject);
            }
        );
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // プレイヤータグがついているか確認
        if (collision.CompareTag("Player"))
        {
            K_PlayerOnTrigger = true;
            player = collision.GetComponent<PlayerController>();

            if (getText != null)
                getText.text = TextString;
        }

        ShowDiscovery();
        if (getTextCanvas != null)
            getTextCanvas.SetActive(true);
        if (!collision.CompareTag("Player")) return;

        //isPlayerInRange = true;
        player = collision.GetComponent<PlayerController>();

        if (getText != null)
            getText.text = TextString;

        ShowDiscovery();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            K_PlayerOnTrigger = false;
            player = null;
        }

        HideDiscovery();

        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
        if (!collision.CompareTag("Player")) return;

        //isPlayerInRange = false;
        player = null;
        //isPlayerInRange = false;

        HideDiscovery();
    }


    public void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);
        // SE再生
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.Discovery, 0.2f);
        }
    }

    // 離れた
    public void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
    }
}
