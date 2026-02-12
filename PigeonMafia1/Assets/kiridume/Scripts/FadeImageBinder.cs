using UnityEngine;
using UnityEngine.UI;

public class FadeImageBinder : MonoBehaviour
{
    void Awake()
    {
        if (K_GameManager.Instance != null)
        {
            K_GameManager.Instance.SetFadeImage(GetComponent<Image>());
        }
    }
}
