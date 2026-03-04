using UnityEngine;
using UnityEngine.UI;

public class BattleSliderController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider battleSlider;       // スライダー
    public RectTransform playerIcon;  // プレイヤーアイコン
    public RectTransform enemyIcon;   // 敵アイコン

    [Header("Settings")]
    public float iconShakeAmount = 5f;   // アイコンの揺れ幅
    public float iconShakeSpeed = 5f;    // 揺れ速度

    [Header("Scores")]
    public int playerScore = 0;
    public int enemyScore = 0;

    private float centerValue;  // スライダー中央値
    private Vector3 playerBasePos;
    private Vector3 enemyBasePos;

    void Start()
    {
        if (battleSlider != null)
        {
            centerValue = (battleSlider.maxValue + battleSlider.minValue) / 2f;
        }

        if (playerIcon != null)
            playerBasePos = playerIcon.localPosition;

        if (enemyIcon != null)
            enemyBasePos = enemyIcon.localPosition;
    }

    void Update()
    {
        // スライダー更新
        if (battleSlider != null)
        {
            // スコア差を中央を基準にスライダーValueに反映
            float diff = enemyScore - playerScore;
            battleSlider.value = centerValue + diff;
        }

        // アイコン揺れ演出
        if (playerIcon != null)
        {
            float shake = Mathf.Sin(Time.time * iconShakeSpeed) * iconShakeAmount;
            playerIcon.localPosition = playerBasePos + new Vector3(shake, 0, 0);
        }

        if (enemyIcon != null)
        {
            float shake = Mathf.Sin(Time.time * iconShakeSpeed + Mathf.PI) * iconShakeAmount; // 反対位相
            enemyIcon.localPosition = enemyBasePos + new Vector3(shake, 0, 0);
        }
    }

    // 外部からスコア更新
    public void SetPlayerScore(int score)
    {
        playerScore = score;
    }

    public void SetEnemyScore(int score)
    {
        enemyScore = score;
    }
}
