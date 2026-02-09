using UnityEngine;
using UnityEngine.SceneManagement;

public class L1BeforTheme : MonoBehaviour
{
    private string themes;
    private string nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = "く,そ,っ,た,れ,の,侵,入,者,、,戦,う,覚,悟,は,で,き,て,い,る,の,か,！,！";
        nameStr = "Fi-o";
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            index++;
            if (index < 1)
            {
                GetComponent<Talking>().Talk(themes, nameStr);
            }
            else
            {
                SceneManager.LoadScene("Level1Scene");
            }
        }
    }
}
