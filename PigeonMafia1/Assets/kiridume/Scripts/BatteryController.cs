using UnityEngine;

public class BatteryController : MonoBehaviour
{
    public float K_rechargeAmount = 30f;

    public string BatteryMessage = "バッテリーを拾いました";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // プレイヤータグがついているか確認
        if (collision.CompareTag("Player"))
        {
            PlayerController player = collision.GetComponent<PlayerController>();
            if (player != null)
            {
                player.RechargeBattery(K_rechargeAmount);

                // GameManager に
                K_GameManager.Instance
                    ?.ShowItemMessage(BatteryMessage);

                Destroy(gameObject); // 電池を消す
            }
        }

        /*PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            player.RechargeBattery(K_rechargeAmount);
            Destroy(gameObject); // 電池を消す
        }*/
    }
}
