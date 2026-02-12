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

    //Ÿ‚Á‚½‚Æ‚«‚ÉŒÄ‚Ô(ƒ}ƒbƒv‚Ì“G‚ªÁ‚¦‚é)
    void OnBattleWin()
    {
        string enemyId = K_GameManager.Instance.currentEnemyId;

        // Œ‚”j“o˜^
        K_GameManager.Instance.defeatedEnemyIds.Add(enemyId);

        // š ƒAƒCƒeƒ€‰ğ•ú“o˜^
        K_GameManager.Instance.unlockedItemIds.Add(enemyId);

        if (!string.IsNullOrEmpty(enemyId))
        {
            K_GameManager.Instance.defeatedEnemyIds.Add(enemyId);
        }

        SceneManager.LoadScene("yuanpeiyu");
    }

    //‹È‚°‚½‚Æ‚«‚ÉŒÄ‚Ô(ƒ}ƒbƒv‚Ì“G‚ªÁ‚¦‚È‚¢)
    void OnBattleLose()
    {
        // ‰½‚à‹L˜^‚µ‚È‚¢
        SceneManager.LoadScene("yuanpeiyu");
    }
}
