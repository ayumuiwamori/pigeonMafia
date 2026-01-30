using System;

/// <summary>
/// インベントリ内のアイテム（定義 + 数量）
/// </summary>
[Serializable]
public class InventoryItem
{
    public IItem Definition { get; set; }
    public int Quantity { get; set; }

    public InventoryItem(IItem definition, int quantity = 1)
    {
        Definition = definition;
        Quantity = quantity;
    }

    // シリアライズ用のコンストラクタ（パラメータなし）
    public InventoryItem()
    {
        Quantity = 1;
    }
}
