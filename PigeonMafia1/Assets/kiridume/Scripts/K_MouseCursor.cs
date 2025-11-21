using UnityEngine;

public class K_MouseCursor : MonoBehaviour
{
    public Texture2D K_cursorTexture;
    public Vector2 K_hotSpot = Vector2.zero;
    public CursorMode K_cursorMode = CursorMode.Auto;

    void Start()
    {
        Cursor.SetCursor(K_cursorTexture, K_hotSpot,K_cursorMode);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
