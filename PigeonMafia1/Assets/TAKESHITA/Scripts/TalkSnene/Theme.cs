using UnityEngine;

public class Theme : MonoBehaviour
{
    private string[] themes;
    private string nameStr;
    private int index;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        themes = new string[4] { "‹_,‰€,¸,É,‚Ì,à,‚Ì,º", "”,s,–³,í,‚Ì,‹¿,‚«,‚ ,‚è", "›O,—…,‘o,÷,‚Ì,‰Ô,‚Ì,F", "·,Ò,•K,Š,‚Ì,—,‚ğ,‚ ,‚ç,‚Í,‚·" };
        nameStr = "•½‰Æ•¨Œê";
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
