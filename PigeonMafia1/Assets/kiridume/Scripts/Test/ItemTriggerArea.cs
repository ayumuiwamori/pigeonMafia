using UnityEngine;

public class ItemTriggerArea : MonoBehaviour
{
    /*public GameObject hintIcon; // 感叹号 / 提示UI*/

    [Header("Player側UI")]
    public GameObject getTextCanvas; // Playerの頭上UI

    [Header("取得処理")]
    public ItemHint itemHint;

    private bool playerInRange = false;

    void Start()
    {
        if (getTextCanvas != null)
            getTextCanvas.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (itemHint != null)
            {
                itemHint.Obtain();
            }

            if (getTextCanvas != null)
                getTextCanvas.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (getTextCanvas != null)
                getTextCanvas.SetActive(true);

            // Detection を Discovery に切り替え
            if (itemHint != null)
                itemHint.ShowDiscovery();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (getTextCanvas != null)
                getTextCanvas.SetActive(false);

            // Detection を Undiscovered に戻す
            if (itemHint != null)
                itemHint.HideDiscovery();
        }
    }
}
