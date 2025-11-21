using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Interect : MonoBehaviour
{
    [SerializeField]
    GameObject InteractTextUI;
    GameObject LockonTarget;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (InteractTextUI != null)
        {
            InteractTextUI.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (InteractTextUI.activeSelf)　　//画面にテキストが表示されているときに
        { 
            if (Input.GetKeyDown(KeyCode.F))
            {
                Debug.Log("なんかアイテムを拾った！！");
                //何らかのアイテムを取得
            }
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)　　//collの範囲内でimageを表示
    {

        if (InteractTextUI != null)
        {
            InteractTextUI.SetActive(true);
        }
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        InteractTextUI.SetActive(false);
    }
}
