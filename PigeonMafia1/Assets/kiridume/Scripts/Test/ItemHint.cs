using UnityEngine;

public class ItemHint : MonoBehaviour
{
    public GameObject exclamationMark; // 感叹号对象

    void Start()
    {
        exclamationMark.SetActive(false);
    }

    public void ShowHint()
    {
        exclamationMark.SetActive(true);
        Debug.Log("アイテムを取得する");
    }

    public void HideHint()
    {
        if (exclamationMark != null) // nullチェック
        {
            exclamationMark.SetActive(false);
            Debug.Log("アイテムから離れる");
        }
    }
}
