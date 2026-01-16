using UnityEngine;

public class ControllerUI : MonoBehaviour
{
    [SerializeField] private GameObject instructionUI; // 親UIをインスペクタで設定
    [SerializeField] private GameObject mapUI;         // マップUI
    [SerializeField] private GameObject compasUI; //コンパスのUI

    private bool isInstructionVisible = true;
    private bool isMapVisible = false;

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            isInstructionVisible = !isInstructionVisible;
            instructionUI.SetActive(isInstructionVisible);
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMapVisible = !isMapVisible;
            mapUI.SetActive(isMapVisible);
        }
    }
}
