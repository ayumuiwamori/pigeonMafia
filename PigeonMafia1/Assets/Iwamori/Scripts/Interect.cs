using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Collider2D))]
public class Interect : MonoBehaviour
{
    [SerializeField]
    GameObject InteractTextUI;
  
    GameObject LockonTarget;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (InteractTextUI != null)
        {
            InteractTextUI.SetActive(false);
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E)&& (LockonTarget != null))
        {
            
                PickItem();
            
        }
    }
    public enum ItemType
    {
       BOSS_Hint1,
              BOSS_Hint2,
              BOSS_Hint3
    }

    [SerializeField] private ItemType type;

    public void Initialize()
    {
        Collider2D colliderCache = GetComponent<Collider2D>();
        colliderCache.enabled = false;

        Transform transformCache = transform;
        Vector3 dropPosition = transformCache.localPosition +
                               new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transformCache.DOLocalMove(dropPosition, 0.5f));

        Vector3 defaultScale = transformCache.localScale;
        transformCache.localScale = Vector3.zero;
        sequence.Append(transformCache.DOScale(defaultScale, 0.5f).SetEase(Ease.OutBounce));

        sequence.OnComplete(() => { colliderCache.enabled = true; });
    }
    // Update is called once per frame
    
    public void OnTriggerEnter2D(Collider2D collision)　　//collの範囲内でimageを表示
    {

        if (InteractTextUI != null)
        {
            InteractTextUI.SetActive(true);
        }



        if (!collision.CompareTag("Player"))
        {
            LockonTarget =collision.gameObject;
            if (InteractTextUI != null)
            {
                InteractTextUI.SetActive(true);
            }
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
        Debug.Log("なんかアイテムを拾った！！");
        //何らかのアイテムを取得
    }
    public void OnTriggerExit2D(Collider2D collision)
    {

        if (InteractTextUI != null)
        {
            InteractTextUI.SetActive(false);
        }
    }
    
}
