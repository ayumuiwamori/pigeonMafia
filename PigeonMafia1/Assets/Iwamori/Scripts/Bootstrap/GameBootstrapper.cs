using UnityEngine;

/// <summary>
/// ゲーム起動時に依存性を構成する Bootstrapper
/// すべてのビジネスロジックをセットアップします
/// </summary>
public class GameBootstrapper : MonoBehaviour
{
    private static GameBootstrapper instance;
    private static ItemPickupService pickupService;

    void Awake()
    {
        // Singleton パターンで複数インスタンス化を防止
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Initialize()
    {
        Debug.Log("[GameBootstrapper] ゲーム初期化を開始しています...");

        // 1. ItemRegistry を初期化（Resources/Items からアイテムをロード）
        ItemRegistry registry = ItemRegistry.Instance;

        // 2. 永続化層を構成
        IItemRepository repository = new PlayerPrefsItemRepository();

        // 3. ドメイン層を構成
        Inventory inventory = new Inventory(repository);
        inventory.Load();  // 前回のセッションから読み込み

        // 4. ビジネスロジック層を構成
        pickupService = new ItemPickupService(inventory);

        Debug.Log("[GameBootstrapper] ゲーム初期化が完了しました");
    }

    /// <summary>
    /// シーン内の全ての InteractionHandler に ItemPickupService を注入する
    /// </summary>
    public static void InjectServices()
    {
        if (pickupService == null)
        {
            Debug.LogError("[GameBootstrapper] ItemPickupService がまだ初期化されていません");
            return;
        }

        InteractionHandler[] handlers = FindObjectsByType<InteractionHandler>(FindObjectsSortMode.None);
        foreach (var handler in handlers)
        {
            handler.SetPickupService(pickupService);
            Debug.Log("[GameBootstrapper] InteractionHandler に ItemPickupService を注入しました");
        }
    }

    /// <summary>
    /// 外部からサービスを取得するメソッド
    /// </summary>
    public static ItemPickupService GetPickupService()
    {
        return pickupService;
    }
}
