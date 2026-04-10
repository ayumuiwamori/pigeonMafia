using UnityEngine;

public class UIVisibliController : MonoBehaviour
{
    [SerializeField] GameObject gameplayUIRoot;

    public void HideGameplayUI()
    {
        // nullチェック
        if (gameplayUIRoot != null)
            gameplayUIRoot.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        // nullチェック
        if (gameplayUIRoot != null)
            gameplayUIRoot.SetActive(true);
    }
}
