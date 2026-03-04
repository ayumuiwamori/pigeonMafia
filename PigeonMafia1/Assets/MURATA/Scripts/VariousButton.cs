using UnityEngine;
using UnityEngine.SceneManagement;
public class VariousButton : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void onClickStartButton()
    {
        //BGMManager.Instance.PlayGameBGM();
        //SceneManager.LoadScene("K_StartScene");

        if (K_GameManager.Instance != null)
        {
            K_GameManager.Instance.ResetAllAndLoad("K_StartScene");
        }
        else
        {
            // ñúÇ™àÍGameManagerÇ™Ç‹Çæñ≥Ç¢èÍçá
            SceneManager.LoadScene("K_StartScene");
        }
    }
    public void onClickOptionButton()
    {
        SceneManager.LoadScene("OptionSeen");
        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    configPanel.SetActive(true);
        //    Debug.Log(Equals("ÉIÉvÉVÉáÉìâÊñ Ç÷à⁄ìÆ"));
        //    SceneManager.LoadScene("OptionSeen");

        //}

    }
    public void onClickStaffButton()
    {
        SceneManager.LoadScene("Staff");
    }
    public void onClickReturntButton()
    {
        SceneManager.LoadScene("Title");
    }

    public void onClickBackGameButton()
    {
        SceneManager.LoadScene("K_StartScene");
    }
    public void onClickExitButton()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void onClickLoadButton()
    {
        K_GameManager.Instance.LoadGameFromTitle("yuanpeiyu");
    }
    public void onClickEXTRAButton()
    {
        SceneManager.LoadScene("ExtraScene");
    }


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    configPanel.SetActive(true);
        //}
    }
}
