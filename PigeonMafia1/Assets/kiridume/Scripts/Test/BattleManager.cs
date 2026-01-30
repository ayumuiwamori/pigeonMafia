using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    public int currentBattleIndex = 0; // 当前应该进行第几场（0~4）

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartBattle(int battleIndex)
    {
        if (battleIndex != currentBattleIndex)
        {
            Debug.Log("还没轮到这场战斗");
            return;
        }

        Debug.Log($"进入第 {battleIndex + 1} 场战斗");

        // 👉 这里以后接真正战斗系统
        EndBattle();
    }

    void EndBattle()
    {
        currentBattleIndex++;
        Debug.Log("战斗结束，解锁下一场");
    }
}
