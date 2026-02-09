using UnityEngine;

public class L1Theme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[3] { "く,そ,・,・,・,負,け,た,の,か,・,・,・,お,前,、,鳩,じ,ゃ,な,い,な,？,何,を,し,に,来,た,！", "も,う,抵,抗,す,る,な,。,知,っ,て,い,る,こ,と,を,す,べ,て,話,せ,。", "T,a,m,a,k,o,の,兄,貴,は,お,前,を,許,さ,な,い,ぞ,。,電,気,で,殺,さ,れ,る,の,を,待,つ,ん,だ,な,！" };
        nameStr = new string[2] { "Fi-o", "Akiya" };
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //index == 1 ? nameIndex = 1 : nameIndex = 0;
            GetComponent<Talking>().Talk(themes[index], nameStr[nameIndex]);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}
