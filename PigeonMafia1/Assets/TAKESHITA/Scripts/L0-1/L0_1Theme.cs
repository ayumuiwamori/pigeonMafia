using UnityEngine;

public class L0_1Theme : MonoBehaviour
{
    private string[] themes;
    private string nameStr;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[4] { "ち,ょ,っ,と,君,は,、,人,間,な,の,？,…,…,違,う,、,カ,ラ,ス,か,？", "イ,ラ,イ,ラ,の,グ,レ,ン,グ,ル,ー,プ,を,探,し,に,来,た,の,？", "さ,あ,ー,内,情,は,あ,ま,り,知,ら,な,い,。,R,e,r,i,は,知,っ,て,い,る,。", "R,e,r,i,は,た,ぶ,ん,倉,庫,の,入,口,に,い,る,か,、,た,ぶ,ん,だ,け,ど,…,…" };
        nameStr = "Hitomi";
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
