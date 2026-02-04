using UnityEngine;
using UnityEngine.SceneManagement;
public class VariousButton : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void onClickStartButton()
    {
        BGMManager.Instance.PlayGameBGM();
        SceneManager.LoadScene("GameSeen1");
        
    }
    public void onClickOptionButton()
    {
        SceneManager.LoadScene("OptionSeen");
        //if (Input.GetKeyDown(KeyCode.Escape))
        //{
        //    configPanel.SetActive(true);
        //    Debug.Log(Equals("ƒIƒvƒVƒ‡ƒ“‰æ–Ê‚ÖˆÚ“®"));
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
        SceneManager.LoadScene("GameSeen1");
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
        SceneManager.LoadScene(" ");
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
