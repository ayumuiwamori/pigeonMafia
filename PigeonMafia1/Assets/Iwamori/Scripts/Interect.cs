using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class Interect : MonoBehaviour
{
    [Header("Detection UI（Canvas内）")]
    public GameObject undiscoveredUI;
    public GameObject discoveryUI;
    [Header("Player側UI")]
    public GameObject getTextCanvas; // Playerの頭上UI
    [SerializeField] Text text;
    [Header("表示する文章")]
    [TextArea]
    [SerializeField] string displayMessage;

    [Header("ItemID（一意）")]
    [SerializeField] private string itemId;

    [SerializeField] private string requiredEnemyId;


    private GameObject lockonTarget;
    private Collider2D colliderCache;
    private Transform transformCache;
    private bool isPlayerInRange;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        colliderCache = GetComponent<Collider2D>();
        transformCache = transform;

        if (colliderCache != null)
        {
            colliderCache.isTrigger = true; // トリガーとして扱う
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ★ 敵撃破後でなければ出さない
        if (!string.IsNullOrEmpty(requiredEnemyId))
        {
            if (K_GameManager.Instance == null ||
                !K_GameManager.Instance.unlockedItemIds.Contains(requiredEnemyId))
            {
                gameObject.SetActive(false);
                return;
            }
        }

        // すでに取得済みなら消す
        if (!string.IsNullOrEmpty(itemId)
            && K_GameManager.Instance != null
            && K_GameManager.Instance.obtainedItemIds.Contains(itemId))
        {
            Destroy(gameObject);
            return;
        }

        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);

        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E)) // Eキーが押されたらアイテムを拾う
        {
            PickItem();
            // GameManager に
            K_GameManager.Instance
                ?.ShowItemMessage("てがかりを手に入れました");
            SEManager.Instance.Play(SEType.BatteryGet, 0.2f);
        }

    }

    public enum ItemType // アイテムの種類
    {
        None,
        Hint1,
        BOSS_Hint1,
        BOSS_Hint2,
        BOSS_Hint3
    }

    [SerializeField] private ItemType type;
    [SerializeField] private bool removeBossHintOnInteract = false; // ノート等でBOSS_Hint1を消したい場合にチェック

    public void Initialize()  // アイテムを近くに落としたように見せる
    {
        if (colliderCache == null) colliderCache = GetComponent<Collider2D>();
        colliderCache.enabled = false;

        if (transformCache == null) transformCache = transform;

        Vector3 dropPosition = transformCache.localPosition +
                               new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transformCache.DOLocalMove(dropPosition, 0.5f));

        Vector3 defaultScale = transformCache.localScale;
        transformCache.localScale = Vector3.zero;
        sequence.Append(transformCache.DOScale(defaultScale, 0.5f).SetEase(Ease.OutBounce));

        sequence.OnComplete(() => { colliderCache.enabled = true; });
    }

    // このオブジェクトがトリガーに入ったとき
    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"OnTriggerEnter2D: '{gameObject.name}' collided with '{collision.gameObject.name}' (Tag={collision.gameObject.tag})");

        if (!collision.CompareTag("Player"))
        {
            return;
        }
        if (text != null)
            text.text = displayMessage;

        lockonTarget = collision.gameObject;
        isPlayerInRange = true;

        ShowDiscovery();

    }

    void PickItem()
    {
        Debug.Log("itemIdの中身: [" + itemId + "]");
        // 取得済みとして記録
        if (!string.IsNullOrEmpty(itemId))
        {
            K_GameManager.Instance?.obtainedItemIds.Add(itemId);
        }
        else
        {
            Debug.Log("itemIdが空なので追加されていません！");
        }
        OwnedItemsData.Instance.Add(type);
        //OwnedItemsData.Instance.Save();

        foreach (var item in OwnedItemsData.Instance.OwnedItems)
        {
            Debug.Log($"{item.Type}を{item.Number}個所持");
        }


        // ★ ここを追加
        //K_GameManager.Instance?.RefreshAllItemUI();


        Destroy(gameObject);
        Debug.Log("なんかアイテム拾った！！");

        // ノートなどのインタラクトでBOSS_Hint1を消す設定がある場合
        if (removeBossHintOnInteract && OwnedItemsData.Instance != null)
        {
            OwnedItemsData.Instance.Remove(ItemType.BOSS_Hint1);
            Debug.Log("BOSS_Hint1 を削除しました（ノートとインタラクト）");
        }
    }

    // トリガーから出たとき
    public void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log($"OnTriggerExit2D: '{gameObject.name}' exit by '{collision.gameObject.name}' (Tag={collision.gameObject.tag})");

        if (!collision.CompareTag("Player"))
        {
            return;
        }

        lockonTarget = null;
        isPlayerInRange = false;

        HideDiscovery();


    }
    public void ShowDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(false);

        if (discoveryUI != null)
            discoveryUI.SetActive(true);
        if (getTextCanvas != null)
            getTextCanvas.SetActive(true);
        // SE再生
        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.Discovery, 0.3f);
        }
    }

    // 離れた
    public void HideDiscovery()
    {
        if (undiscoveredUI != null)
            undiscoveredUI.SetActive(true);

        if (discoveryUI != null)
            discoveryUI.SetActive(false);
        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
    }

    public string GetItemId()
    {
        return itemId;
    }
}
