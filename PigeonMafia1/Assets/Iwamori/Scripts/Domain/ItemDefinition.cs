using UnityEngine;

/// <summary>
/// アイテムの具体的な定義
/// Inspector で編集可能な ScriptableObject として使用
/// </summary>
[CreateAssetMenu(fileName = "ItemDefinition", menuName = "Items/Item Definition")]
public class ItemDefinition : ScriptableObject, IItem
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Icon => icon;

    // 注：ValidationのためのOnValidateメソッド（Editorでのみ実行）
#if UNITY_EDITOR
    void OnValidate()
    {
        if (string.IsNullOrEmpty(id))
        {
            id = name.ToLower().Replace(" ", "_");
        }
    }
#endif
}
