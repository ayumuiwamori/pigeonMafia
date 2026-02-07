using UnityEngine;

public class UIVisibliController : MonoBehaviour
{
    [SerializeField] GameObject gameplayUIRoot;

    public void HideGameplayUI()
    {
        if (gameplayUIRoot != null)
            gameplayUIRoot.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        if (gameplayUIRoot != null)
            gameplayUIRoot.SetActive(true);
    }
}
