using UnityEngine;
using UnityEngine.SceneManagement;

public class a : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnBattleWin();
        }
    }

    //勝ったときに呼ぶ(マップの敵が消える)
    void OnBattleWin()
    {
        string enemyId = K_GameManager.Instance.currentEnemyId;

        if (!string.IsNullOrEmpty(enemyId))
        {
            K_GameManager.Instance.defeatedEnemyIds.Add(enemyId);
        }

        SceneManager.LoadScene("yuanpeiyu");
    }

    //曲げたときに呼ぶ(マップの敵が消えない)
    void OnBattleLose()
    {
        // 何も記録しない
        SceneManager.LoadScene("yuanpeiyu");
    }
}
