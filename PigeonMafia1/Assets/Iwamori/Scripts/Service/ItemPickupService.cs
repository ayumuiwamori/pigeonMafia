using UnityEngine;

/// <summary>
/// アイテムピックアップのビジネスロジック
/// UI層とドメイン層を仲介する
/// </summary>
public class ItemPickupService
{
    private Inventory inventory;

    public ItemPickupService(Inventory inventory)
    {
        this.inventory = inventory;
    }

    /// <summary>
    /// アイテムをピックアップして所有物に追加
    /// </summary>
    public void PickupItem(IItem item, int quantity = 1)
    {
        if (item == null)
        {
            Debug.LogError("[ItemPickupService] ピックアップするアイテムが null です");
            return;
        }

        // インベントリに追加
        inventory.AddItem(item, quantity);

        // 保存
        inventory.Save();

        // ログ出力
        Debug.Log($"[ItemPickupService] {item.DisplayName} を {quantity} 個ピックアップしました！");
    }

    /// <summary>
    /// アイテムを使用（削除）する
    /// </summary>
    public bool UseItem(IItem item, int quantity = 1)
    {
        if (item == null)
        {
            Debug.LogError("[ItemPickupService] 使用するアイテムが null です");
            return false;
        }

        if (!inventory.HasItem(item, quantity))
        {
            Debug.LogWarning($"[ItemPickupService] {item.DisplayName} が不足しています");
            return false;
        }

        inventory.RemoveItem(item, quantity);
        inventory.Save();

        Debug.Log($"[ItemPickupService] {item.DisplayName} を {quantity} 個使用しました");
        return true;
    }

    /// <summary>
    /// 現在のインベントリを取得
    /// </summary>
    public IInventory GetInventory()
    {
        return inventory;
    }
}
