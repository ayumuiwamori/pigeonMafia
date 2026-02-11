using UnityEngine;

public class BossBeforTheme : MonoBehaviour
{
    private string[] themes;
    private string nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[5] { "あ,の,役,立,た,ず,ど,も,め,・,・,・", "こ,う,な,る,こ,と,は,最,初,か,ら,分,か,っ,て,い,た,。", "だ,が,、,ル,ー,ル,は,守,ら,な,け,れ,ば,な,ら,な,い,。", "俺,を,逮,捕,し,た,い,な,ら,、,ま,ず,俺,に,勝,て,。", "さ,あ,、,最,終,決,戦,だ,。,始,ま,り,だ,ぞ,う,。" };
        nameStr = "BigGray";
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
                //SceneManager.LoadScene("BossShotScene");
            }
        }
    }
}
