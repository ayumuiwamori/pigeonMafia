using UnityEngine;

public class BatteryController : MonoBehaviour
{
    public float K_rechargeAmount = 30f;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player = collision.GetComponent<PlayerController>();
        if (player != null)
        {
            player.RechargeBattery(K_rechargeAmount);
            Destroy(gameObject); // ìdírÇè¡Ç∑
        }
    }
}
