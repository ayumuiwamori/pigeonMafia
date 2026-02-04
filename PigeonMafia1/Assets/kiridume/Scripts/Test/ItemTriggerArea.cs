using UnityEngine;

public class ItemTriggerArea : MonoBehaviour
{
    /*public GameObject hintIcon; // 感叹号 / 提示UI*/

    [Header("UI表示")]
    public GameObject hintIcon;   // ！マーク
    public GameObject getText;    // 「Eキーで取得」

    [Header("取得処理")]
    public ItemHint itemHint;     // ItemHint を参照

    /*private bool isPlayerInside = false;*/
    private bool playerInRange = false;

    void Start()
    {
        if (hintIcon != null)
            hintIcon.SetActive(false);

        if (getText != null)
            getText.SetActive(false);
    }

    void Update()
    {
        /*// プレイヤーが範囲内で Eキー
        if (isPlayerInside && Input.GetKeyDown(KeyCode.E))
        {
            if (itemHint != null)
            {
                itemHint.Obtain();
            }
        }*/
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            itemHint.Obtain();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        /*if (other.GetComponentInParent<PlayerController>() != null)
        {
            isPlayerInside = true;

            if (hintIcon != null)
                hintIcon.SetActive(true);

            if (getText != null)
                getText.SetActive(true);
        }*/
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = true;
            if (hintIcon != null) hintIcon.SetActive(true);
            if (getText != null) getText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        /*if (other.GetComponentInParent<PlayerController>() != null)
        {
            isPlayerInside = false;

            if (hintIcon != null)
                hintIcon.SetActive(false);

            if (getText != null)
                getText.SetActive(false);
        }*/
        if (other.GetComponent<PlayerController>() != null)
        {
            playerInRange = false;
            if (hintIcon != null) hintIcon.SetActive(false);
            if (getText != null) getText.SetActive(false);
        }
    }
}
