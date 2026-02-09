using UnityEngine;

public class L2BeforTheme : MonoBehaviour
{
    private string[] themes;
    private string nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[2] { "F,i,-,o,は,本,当,に,役,立,た,ず,だ,な,。,僕,が,試,し,て,や,ろ,う,。", "言,葉,で,解,決,で,き,る,こ,と,を,、,ど,う,し,て,わ,ざ,わ,ざ,手,を,出,す,必,要,が,あ,る,？" };
        nameStr = "Tamako";
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            index++;
            if (index < themes.Length)
            {
                GetComponent<Talking>().Talk(themes[index], nameStr);
            }
            else
            {
                //SceneManager.LoadScene("Level2Scene");
            }
        }
    }
}

