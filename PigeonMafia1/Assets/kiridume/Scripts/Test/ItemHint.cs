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
    }

    public void HideHint()
    {
        exclamationMark.SetActive(false);
    }
}
