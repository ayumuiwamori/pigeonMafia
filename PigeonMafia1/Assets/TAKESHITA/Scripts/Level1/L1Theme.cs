using UnityEngine;

public class L1Theme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[3] { "く,そ,っ,た,れ,の,侵,入,者,、,戦,う,覚,悟,は,で,き,て,い,る,の,か,！,！" };
        nameStr = new string[2] { "",""};
        index = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            GetComponent<Talking>().Talk(themes[index], nameStr[]);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}
