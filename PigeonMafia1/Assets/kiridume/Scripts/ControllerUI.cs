using UnityEngine;

public class ControllerUI : MonoBehaviour
{
    // UI参照
    [SerializeField] private GameObject instructionUI; // 親UIをインスペクタで設定
    [SerializeField] private GameObject mapUI;         // マップUI
    [SerializeField] private GameObject compasUI; //コンパスのUI

    private bool isMapVisible = false; // マップが表示されているかどうか

    void Update()
    {
        // Mキーが押された瞬間
        if (Input.GetKeyDown(KeyCode.M))
        {
            // 表示状態を反転
            isMapVisible = !isMapVisible;
            // マップUIの表示/非表示を切り替え
            mapUI.SetActive(isMapVisible);
        }
    }
}
