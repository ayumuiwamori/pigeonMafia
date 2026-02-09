using UnityEngine;

public class L0_2Theme : MonoBehaviour
{
    private string themes;
    //private string[] nameStr;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //themes = new string[5] { "グ,レ,ン,グ,ル,ー,プ,を,探,し,て,い,る,？", "た,だ,F,i,-,o,こ,ん,な,や,つ,見,て,い,る,だ,…,…", "数,日,か,、,ず,っ,と,見,張,っ,て,い,て,、,カ,ー,ス,ポ,ー,テ,ー,シ,ョ,ン,前,に,い,る,。", "短,気,で,汚,ら,し,い,。,ボ,ス,に,も,相,手,に,さ,れ,て,な,い,。", "信,じ,る,か,ど,う,か,は,君,次,第,だ,。" };
        //nameStr = "";
        index = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            //GetComponent<Talking>().Talk(themes[index], nameStr);
            index++;
            if (index >= themes.Length)
            {
                index = 0;
            }
        }
    }
}
