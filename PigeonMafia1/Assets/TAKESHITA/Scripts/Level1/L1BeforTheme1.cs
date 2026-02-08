using UnityEngine;

public class L1BeforTheme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        themes = new string[3] { "く,そ,…,…,負,け,た,の,か,…,…,お,前,、,鳩,じ,ゃ,な,い,な,？,何,を,し,に,来,た,！", "", "" };
        nameStr = new string[2] { ""};
        index = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            GetComponent<Talking>().Talk(themes[index], nameStr[nameIndex]);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}
