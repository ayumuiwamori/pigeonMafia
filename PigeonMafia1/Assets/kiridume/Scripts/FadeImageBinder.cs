using UnityEngine;
using UnityEngine.UI;

public class FadeImageBinder : MonoBehaviour
{
    //Awakeは、このオブジェクトが生成された直後に一度だけ呼ばれる
    void Awake()
    {
        //K_GameManagerにInstanceが存在しているなら
        if (K_GameManager.Instance != null)
        {
            // このオブジェクトにアタッチされているImageコンポーネントを取得して
            // K_GameManagerにフェード用の画像として渡す
            K_GameManager.Instance.SetFadeImage(GetComponent<Image>());
        }
    }
}
