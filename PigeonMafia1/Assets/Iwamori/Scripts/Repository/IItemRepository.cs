/// <summary>
/// アイテム永続化の契約インターフェース
/// </summary>
public interface IItemRepository
{
    void Save(Inventory inventory);
    void Load(Inventory inventory);
}
