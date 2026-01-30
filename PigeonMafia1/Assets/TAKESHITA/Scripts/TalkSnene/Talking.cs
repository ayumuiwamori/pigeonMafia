using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Talking : MonoBehaviour
{
    public GameObject talkingObj;
    private Text talkTxt;
    public GameObject nameObj;
    private Text nameTxt;
    private string talkTheme;
    private string[] talkArr;
    private float dalayTime = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Talk(string theme, string name)
    {
        nameTxt = nameObj.GetComponent<Text>();
        nameTxt.text = name;
        talkTxt = talkingObj.GetComponent<Text>();
        talkTheme = "";
        talkArr = theme.Split(',');
        Coroutine coroutine = StartCoroutine("SetText");
    }

    private IEnumerator SetText()
    {
        foreach (var str in talkArr)
        {
            talkTheme += str;
            talkTxt.text = talkTheme;
            yield return new WaitForSeconds(dalayTime);
        }

    }

}