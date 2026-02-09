using UnityEngine;
using UnityEngine.UI;

public class PlayerHeadText : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (player == null) return;

        Vector3 screenPos =
            Camera.main.WorldToScreenPoint(player.position + offset);

        rect.position = screenPos;
    }
}
