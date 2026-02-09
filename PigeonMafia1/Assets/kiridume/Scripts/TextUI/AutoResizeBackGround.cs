using UnityEngine;
using UnityEngine.UI;

public class AutoResizeBackGround : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] Text targetText;
    [SerializeField] RectTransform backgroundRect;

    [Header("サイズ設定")]
    [SerializeField] float paddingX = 40f;
    [SerializeField] float paddingY = 30f;
    [SerializeField] float minHeight = 80f;

    void LateUpdate()
    {
        if (targetText == null || backgroundRect == null) return;

        float textWidth = targetText.preferredWidth;
        float textHeight = targetText.preferredHeight;

        float width = textWidth + paddingX;
        float height = Mathf.Max(textHeight + paddingY, minHeight);

        backgroundRect.sizeDelta = new Vector2(width, height);
    }
}
