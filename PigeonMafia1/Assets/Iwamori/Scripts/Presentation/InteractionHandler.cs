using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// プレイヤーとの相互作用を処理する UI + 入力層
/// 純粋なプレゼンテーションロジック
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class InteractionHandler : MonoBehaviour
{
    [SerializeField] private Image interactionUI;
    [SerializeField] private ItemDefinition itemDefinition;
    [SerializeField] private bool useAnimationOnPickup = true;
    [SerializeField] private Animator uiAnimator;
    [SerializeField] private string showTrigger = "Show";
    [SerializeField] private string hideTrigger = "Hide";
    
    [Header("テキストアニメーション")]
    [SerializeField] private Text pickupText;
    [SerializeField] private float textAnimationDuration = 1.5f;
    [SerializeField] private float textFadeDistance = 2f;

    private Collider2D colliderCache;
    private bool isPlayerInRange;
    private ItemPickupService pickupService;

    void Awake()
    {
        colliderCache = GetComponent<Collider2D>();
        if (colliderCache != null)
        {
            colliderCache.isTrigger = true;
        }
    }

    void Start()
    {
        // UI を最初は非表示にする
        if (interactionUI != null)
        {
            interactionUI.gameObject.SetActive(false);
        }

        // ItemPickupService はゲーム起動時に GameBootstrapper が設定する
        if (pickupService == null)
        {
            Debug.LogWarning("[InteractionHandler] ItemPickupService が設定されていません");
        }
    }

    void Update()
    {
        // プレイヤーが範囲内で E キーを押したらアイテムをピックアップ
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PickItem();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        isPlayerInRange = true;
        ShowInteractionUI();
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        isPlayerInRange = false;
        HideInteractionUI();
    }

    private void ShowInteractionUI()
    {
        if (interactionUI != null)
        {
            interactionUI.gameObject.SetActive(true);
            interactionUI.enabled = true;
            
            Debug.Log("[InteractionHandler] インタラクションUIを表示");
        }
    }

    private void HideInteractionUI()
    {
        if (interactionUI != null)
        {
            interactionUI.gameObject.SetActive(false);
            interactionUI.enabled = false;
            
            Debug.Log("[InteractionHandler] インタラクションUIを非表示");
        }
    }

    private void PickItem()
    {
        if (itemDefinition == null)
        {
            Debug.LogError("[InteractionHandler] itemDefinition が設定されていません");
            return;
        }

        if (pickupService == null)
        {
            Debug.LogError("[InteractionHandler] ItemPickupService が設定されていません");
            return;
        }

        // テキストを表示（アニメーションは発動させない）
        ShowPickupText();

        // サービスを通じてアイテムをピックアップ
        pickupService.PickupItem(itemDefinition, 1);

        // UI_Animatorのアニメーション終了後にテキストを消す
        StartCoroutine(WaitForUIAnimationAndHideText());

        // アニメーション付きで削除
        if (useAnimationOnPickup)
        {
            AnimateAndDestroy();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void AnimateAndDestroy()
    {
        // アイテムの出現時と同様の逆アニメーション
        Sequence sequence = DOTween.Sequence();
        
        sequence.Append(transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBounce));
        sequence.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    private void PlayPickupTextAnimation()
    {
        if (pickupText == null)
        {
            return;
        }

        // テキストを有効化
        pickupText.gameObject.SetActive(true);
        pickupText.text = $"{itemDefinition.DisplayName} を取得！";
        
        // 初期設定
        Color textColor = pickupText.color;
        textColor.a = 1f;
        pickupText.color = textColor;

        Vector3 startPosition = pickupText.transform.localPosition;
        Vector3 endPosition = startPosition + Vector3.up * textFadeDistance;

        // アニメーション: 上昇 + フェードアウト
        Sequence textSequence = DOTween.Sequence();
        
        textSequence.Append(pickupText.transform.DOLocalMove(endPosition, textAnimationDuration).SetEase(Ease.OutQuad));
        textSequence.Join(pickupText.DOFade(0f, textAnimationDuration));
        
        textSequence.OnComplete(() =>
        {
            pickupText.gameObject.SetActive(false);
        });
    }

    private void ShowPickupText()
    {
        if (pickupText == null)
        {
            return;
        }

        // テキストを表示するだけ（アニメーションなし）
        pickupText.gameObject.SetActive(true);
        pickupText.text = $"{itemDefinition.DisplayName} を取得！";
        
        // テキストの透明度をリセット
        Color textColor = pickupText.color;
        textColor.a = 1f;
        pickupText.color = textColor;

        // 位置をリセット
        pickupText.transform.localPosition = Vector3.zero;

        Debug.Log("[InteractionHandler] テキストを表示しました");
    }

    private System.Collections.IEnumerator WaitForUIAnimationAndHideText()
    {
        if (uiAnimator == null)
        {
            yield break;
        }

        // Animator の State Duration を取得
        AnimatorStateInfo stateInfo = uiAnimator.GetCurrentAnimatorStateInfo(0);
        float animationDuration = stateInfo.length;

        Debug.Log($"[InteractionHandler] UI アニメーション時間: {animationDuration} 秒");

        // アニメーション終了まで待機
        yield return new WaitForSeconds(animationDuration);

        // テキストをフェードアウト
        if (pickupText != null && pickupText.gameObject.activeSelf)
        {
            Sequence textOutSequence = DOTween.Sequence();
            textOutSequence.Join(pickupText.DOFade(0f, 0.3f));
            textOutSequence.OnComplete(() =>
            {
                pickupText.gameObject.SetActive(false);
            });
        }

        Debug.Log("[InteractionHandler] テキストをフェードアウトしました");
    }

    /// <summary>
    /// GameBootstrapper から ItemPickupService を注入される
    /// </summary>
    public void SetPickupService(ItemPickupService service)
    {
        pickupService = service;
    }

    /// <summary>
    /// ゲーム起動後にこの GameObject を初期化（アニメーション付き）
    /// </summary>
    public void Initialize()
    {
        if (colliderCache == null)
        {
            colliderCache = GetComponent<Collider2D>();
        }

        // コライダーを一度無効化
        colliderCache.enabled = false;

        // ドロップアニメーション
        Vector3 originalPosition = transform.localPosition;
        Vector3 dropPosition = originalPosition + new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOLocalMove(dropPosition, 0.5f));

        Vector3 defaultScale = transform.localScale;
        transform.localScale = Vector3.zero;
        sequence.Append(transform.DOScale(defaultScale, 0.5f).SetEase(Ease.OutBounce));

        sequence.OnComplete(() =>
        {
            colliderCache.enabled = true;
        });
    }
}
