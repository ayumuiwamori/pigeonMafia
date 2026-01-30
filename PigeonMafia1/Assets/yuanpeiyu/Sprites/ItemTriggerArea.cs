using UnityEngine;

public class ItemTriggerArea : MonoBehaviour
{
    public GameObject hintIcon; // 感叹号 / 提示UI

    private void Start()
    {
        if (hintIcon != null)
            hintIcon.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            if (hintIcon != null)
                hintIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            if (hintIcon != null)
                hintIcon.SetActive(false);
        }
    }
}
