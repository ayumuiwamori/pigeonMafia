using UnityEngine;

public class PanelController : MonoBehaviour
{
    [SerializeField] GameObject configPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (configPanel != null) // null チェックを追加
            {
                configPanel.SetActive(!configPanel.activeSelf);
            }
            else
            {
                Debug.LogWarning("configPanel が割り当てられていません！");
            }
        }
    }
}
