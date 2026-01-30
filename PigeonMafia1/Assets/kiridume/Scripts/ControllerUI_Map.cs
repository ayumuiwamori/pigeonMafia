using UnityEngine;

public class ControllerUI_Map : MonoBehaviour
{
    [SerializeField] private GameObject instructionUI; // 親UIをインスペクタで設定

    private bool isVisible = true;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            isVisible = !isVisible;
            instructionUI.SetActive(isVisible);
        }
    }
}
