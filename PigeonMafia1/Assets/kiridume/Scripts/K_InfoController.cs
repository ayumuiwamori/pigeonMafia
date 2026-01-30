using UnityEngine;

public class K_InfoController : MonoBehaviour
{
    void Update()
    {
        if (gameObject.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInfo();
        }
    }

    private void CloseInfo()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
}
