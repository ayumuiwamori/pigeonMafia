using UnityEngine;

public class BattleTriggerArea : MonoBehaviour
{
    public int battleIndex;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"【Trigger】进入区域的是：{other.name}");

        if (other.CompareTag("Player"))
        {
            Debug.Log($"【Trigger】是玩家，区域战斗Index = {battleIndex}");

            if (BattleManager.Instance == null)
            {
                Debug.LogError("BattleManager.Instance 为 null！");
                return;
            }

            BattleManager.Instance.StartBattle(battleIndex);
        }
    }
}
