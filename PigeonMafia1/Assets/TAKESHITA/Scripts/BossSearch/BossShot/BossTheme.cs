using UnityEnusing UnityEngine;

public class BossTheme : MonoBehaviour
{
    private string[] themes;
    private string[] nameStr;
    private int index;
    private int nameIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[15] ["お,前,は,い,っ,た,い,誰,だ,。,人,間,か,。", "鳥,類,対,策,課,、,0,1,2,1,号,逮,捕,員,。,暴,力,的,占,拠,な,ど,の,容,疑,に,よ,り,、", "灰,幫,組,織,の,中,核,メ,ン,バ,ー,5,名,を,正,式,に,逮,捕,す,る,。", "あ,あ,、,な,る,ほ,ど,・,・,・,小,娘,、,お,前,の,勝,ち,だ,。", "・,・,・", "だ,が,、,俺,た,ち,は,会,っ,た,こ,と,が,な,い,。,小,娘,は,何,を,知,り,た,い,。", "・,・,・,白,い,ヒ,マ,ワ,リ,オ,ウ,ム,を,見,た,こ,と,が,あ,る,か,。", "名,前,は,L,u,k,a,。,飛,行,記,録,の,最,終,消,失,地,点,は,こ,の,工,場,だ,っ,た,。", "・,・,・,お,前,た,ち,は,彼,に,何,を,し,た,。", "・・・・・・あ,あ,、,お,前,と,同,じ,妙,な,帽,子,を,か,ぶ,っ,た,、,あ,の,オ,ウ,ム,か,。", "昨,夜,、,重,傷,を,負,っ,て,俺,の,縄,張,り,に,飛,び,込,ん,で,き,・,・,・", "そ,れ,で,・,・,・,死,ん,だ,。", "死,体,は,・,・,・,朝,、,人,間,に,処,理,さ,れ,た,だ,け,だ,。", "た,だ,、,死,,ぬ,前,に,『,ロ,ロ,ヤ,、,広,場,』,と,言,っ,て,い,た,。,ど,こ,だ,と,思,う,・,・,・", ".,.,.,。,分,か,っ,た,。,情,報,あ,り,が,と,う,。", "な,ら,、,俺,た,ち,を,解,放,し,て,く,れ,な,い,か,。,重,要,な,手,が,か,り,は,渡,し,た,だ,ろ,う,。"];
        nameStr = new string[2] [ "Tamako","Akiya"];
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

