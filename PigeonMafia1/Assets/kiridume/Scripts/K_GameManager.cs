using UnityEngine;
//using System.Linq;

public class K_GameManager : MonoBehaviour
{
    public static K_GameManager Instance;

    public AudioClip stageBGM;

    [Header("UI")]
    public ItemGetMessageUI itemGetMessageUI;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        K_BGMManager.Instance.PlayBGM(stageBGM, 0.4f);
    }

    // ‚Ç‚±‚©‚ç‚Å‚àŒÄ‚×‚é
    public void ShowItemMessage(string message)
    {
        if (itemGetMessageUI != null)
        {
            itemGetMessageUI.ShowMessage(message, null);
        }
    }
    /*
    public void RefreshAllItemUI()
    {
        var uis = Object.FindObjectsByType<ItemGetON_UI_Test>(
        FindObjectsInactive.Include,
        FindObjectsSortMode.None
    );

        foreach (var ui in uis)
        {
            ui.UpdateUI();
        }
    }*/
}
