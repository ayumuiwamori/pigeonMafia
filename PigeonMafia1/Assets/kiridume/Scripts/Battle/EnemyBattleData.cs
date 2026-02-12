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
    public string[] battleMessages;

    [Header("表示用画像")]
    public GameObject enemyImagePrefab;

    [Header("画像表示設定")]
    public Vector2 imageAnchoredPosition = new Vector2(900f, -570f);
    public Vector3 imageScale = new Vector3(5.5f, 9f, 1f);

    [Header("カットイン画像ID")]
    public string cutInEnemyId;

    [Header("遷移先シーン")]
    public string battleSceneName;

    [Header("敵ID（一意）")]
    public string enemyId;
}
