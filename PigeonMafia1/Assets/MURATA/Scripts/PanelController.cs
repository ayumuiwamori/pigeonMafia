using UnityEngine;

public class PanelController : MonoBehaviour
{
    public bool DontDestroyEnabled = true;

    // Use this for initialization
    void Start()
    {
        if (DontDestroyEnabled)
        {
            // Sceneを遷移してもオブジェクトが消えないようにする
            DontDestroyOnLoad(gameObject);
        }
    }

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
