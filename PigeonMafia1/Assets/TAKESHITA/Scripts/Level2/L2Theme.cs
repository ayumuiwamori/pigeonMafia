using UnityEngine;

public class L2Theme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[3] { "君,の,負,け,だ,な,。,。,。", "賭,け,は,賭,け,だ,。,次,は,も,っ,と,強,く,な,る,。", "人,間,よ,、,生,産,エ,リ,ア,の,機,械,の,後,ろ,に,少,し,注,意,し,た,ほ,う,が,い,い,。" };
        nameStr = new string[2] { "Tamako", "Akiya" };
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //index == 0 ? nameIndex = 1 : nameIndex = 0;
            GetComponent<Talking>().Talk(themes[index], nameStr[nameIndex]);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}

