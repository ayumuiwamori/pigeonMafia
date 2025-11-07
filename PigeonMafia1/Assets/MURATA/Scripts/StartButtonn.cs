using UnityEngine;
using UnityEngine.SceneManagement;
public class StartButtonn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void onClickStartButton()
    {
        SceneManager.LoadScene("GameSeen1");
    }




    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
