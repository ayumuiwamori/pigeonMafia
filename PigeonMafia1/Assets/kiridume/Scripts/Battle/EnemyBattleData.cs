using UnityEngine;

[CreateAssetMenu(
    fileName = "EnemyBattleData",
    menuName = "Battle/Enemy Battle Data"
)]

public class EnemyBattleData : ScriptableObject
{
    [Header("基本")]
    public string enemyName;

    [Header("セリフ")]
    [TextArea]
    public string battleMessage;

    [Header("表示用画像")]
    public GameObject enemyImagePrefab;

    [Header("遷移先シーン")]
    public string battleSceneName;
}
