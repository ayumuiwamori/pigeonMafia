using UnityEngine;
using UnityEngine.SceneManagement;

public class K_Enemy01 : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 衝突したオブジェクトが敵かどうかを判定
        if (collision.gameObject.CompareTag("Player"))
        {
            // 戦闘シーンに遷移
            SceneManager.LoadScene("Level1Scene"); // "BattleScene" は実際の戦闘シーン名に変更
        }
    }
    void Start()
    {
        
    }
    void Update()
    {
        
    }
}
