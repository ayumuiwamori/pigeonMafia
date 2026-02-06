using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ImageController : MonoBehaviour
{
    public GameObject image1;
    public GameObject image2;
    public GameObject image3;
    public GameObject image4;
    public Button button;

    private bool canShowImage4 = false;

    void Start()
    {
        image1.SetActive(true);
        image2.SetActive(false);
        image3.SetActive(false);
        image4.SetActive(false);

        button.gameObject.SetActive(true);
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        // 圖片二出現
        image2.SetActive(true);

        // Button 消失
        button.gameObject.SetActive(false);

        StartCoroutine(ShowImage3Later());
    }

    IEnumerator ShowImage3Later()
    {
        yield return new WaitForSeconds(3f);

        // 圖片一、二消失
        image1.SetActive(false);
        image2.SetActive(false);

        // 圖片三出現
        image3.SetActive(true);

        // 允許點擊螢幕顯示圖片四
        canShowImage4 = true;
    }

    void Update()
    {
        // 階段 3：點擊螢幕顯示圖片四
        if (canShowImage4 && Input.GetMouseButtonDown(0))
        {
            image4.SetActive(true);
            canShowImage4 = false; // 防止重複觸發
        }
    }
}
