using UnityEngine;

public class ControllerUI : MonoBehaviour
{
    [SerializeField] private GameObject instructionUI; // 親UIをインスペクタで設定

    private bool isVisible = true;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isVisible = !isVisible;
            instructionUI.SetActive(isVisible);
        }
    }
}
