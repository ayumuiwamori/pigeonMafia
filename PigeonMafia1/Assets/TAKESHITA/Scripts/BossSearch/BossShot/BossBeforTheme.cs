using UnityEngine;

public class BossBeforTheme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[4] { "", "", "", "" };
        nameStr = new string[2] { ""};
        index = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            GetComponent<Talking>().Talk(themes[index], nameStr);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}
