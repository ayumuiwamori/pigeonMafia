using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class Interect : MonoBehaviour
{
    [SerializeField] private Image ImagePrefab;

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
        if (ImagePrefab != null) // 最初はイメージを非表示
        {
            ImagePrefab.gameObject.SetActive(false);
            ImagePrefab.enabled = false;
        }
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E)) // Eキーが押されたらアイテムを拾う
        {
            PickItem();
        }

     
    }

    public enum ItemType // アイテムの種類
    {
        Item1,
        BOSS_Hint1,
        BOSS_Hint2,
        BOSS_Hint3
    }

    [SerializeField] private ItemType type;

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

        lockonTarget = collision.gameObject;
        isPlayerInRange = true;

        if (ImagePrefab != null)
        {
            Debug.Log("Interect: enabling ImagePrefab");
            ImagePrefab.gameObject.SetActive(true);
            ImagePrefab.enabled = true;
        }
        else
        {
            Debug.LogWarning("Interect: ImagePrefab is not assigned in inspector.");
        }
    }

    void PickItem()
    {
        OwnedItemsData.Instance.Add(type);
        OwnedItemsData.Instance.Save();

        foreach (var item in OwnedItemsData.Instance.OwnedItems)
        {
            Debug.Log($"{item.Type}を{item.Number}個所持");
        }

        Destroy(gameObject);
        Debug.Log("なんかアイテム拾った！！");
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

        if (ImagePrefab != null)
        {
            Debug.Log("Interect: disabling ImagePrefab");
            ImagePrefab.gameObject.SetActive(false);
            ImagePrefab.enabled = false;
        }
    }
}
