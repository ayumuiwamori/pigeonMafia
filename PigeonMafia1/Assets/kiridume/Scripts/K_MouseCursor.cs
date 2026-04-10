using UnityEngine;

public class K_MouseCursor : MonoBehaviour
{
    // カーソル設定
    public Texture2D K_cursorTexture;// 使用するカーソル画像

    public Vector2 K_hotSpot = Vector2.zero; // カーソルの「クリック判定位置」

    public CursorMode K_cursorMode = CursorMode.Auto; // カーソルの描画モード

    void Start()
    {
        Cursor.SetCursor(K_cursorTexture, K_hotSpot, K_cursorMode);
    }
}
