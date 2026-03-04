using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

[System.Serializable]

class GameSaveData
{
    public List<string> obtainedItemIds;
    public List<string> unlockedItemIds;

    // プレイヤー位置を追加
    public float playerPosX;
    public float playerPosY;
    public float playerPosZ;

    public float battery;   // battery
}

public class K_GameManager : MonoBehaviour
{
    //public static K_GameManager Instance;
    public static K_GameManager _instance;

    [Header("UI")]
    public ItemGetMessageUI itemGetMessageUI;

    [Header("Player State")]
    public Vector3 savedPlayerPosition;
    public bool hasSavedPlayerPosition = false;

    [Header("Destroyed Objects")]
    public HashSet<string> destroyedObjectIds = new HashSet<string>();

    public string currentEnemyId;
    public HashSet<string> defeatedEnemyIds = new HashSet<string>();

    // ↓ ここに追加
    public HashSet<string> unlockedItemIds = new HashSet<string>();

    public HashSet<string> obtainedItemIds = new HashSet<string>();

    public float savedBattery;
    public bool hasSavedBattery = false;

    [Header("Fade")]
    [SerializeField] Image fadeImage;
    [SerializeField] float fadeDuration = 1.5f;

    public void SavePlayerPosition(Transform player)
    {
        savedPlayerPosition = player.position;
        hasSavedPlayerPosition = true;
    }

    public static K_GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<K_GameManager>();

                if (_instance == null)
                {
                    GameObject go = new GameObject("K_GameManager");
                    _instance = go.AddComponent<K_GameManager>();
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {

    }

    // どこからでも呼べる
    public void ShowItemMessage(string message)
    {
        if (itemGetMessageUI != null)
        {
            itemGetMessageUI.ShowMessage(new string[] { message }, null);
        }
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey("GameSave"))
        {
            Debug.Log("セーブデータなし");
            return;
        }

        string json = PlayerPrefs.GetString("GameSave");
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        obtainedItemIds = new HashSet<string>(data.obtainedItemIds);

        // ★追加
        unlockedItemIds = new HashSet<string>(data.unlockedItemIds);

        // ★ 位置は「保存しておくだけ」
        savedPlayerPosition = new Vector3(
            data.playerPosX,
            data.playerPosY,
            data.playerPosZ
        );

        hasSavedPlayerPosition = true;

        savedBattery = data.battery;
        hasSavedBattery = true;

        // ★ これ追加
        RefreshItemObjects();
    }

    public void Save()
    {
        GameSaveData data = new GameSaveData();

        data.obtainedItemIds = new List<string>(obtainedItemIds);

        // ★追加
        data.unlockedItemIds = new List<string>(unlockedItemIds);

        // ★ プレイヤー位置保存
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            data.playerPosX = pos.x;
            data.playerPosY = pos.y;
            data.playerPosZ = pos.z;
        }

        // 追加（PlayerControllerを取得）
        PlayerController pc = player.GetComponent<PlayerController>();
        data.battery = pc.GetCurrentBattery();

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("GameSave", json);
        PlayerPrefs.Save();

        Debug.Log("GameManagerセーブ完了");
    }

    public void RefreshItemObjects()
    {
        var items = FindObjectsByType<Interect>(FindObjectsSortMode.None);

        foreach (var item in items)
        {
            if (!string.IsNullOrEmpty(item.name))
            {
                string id = item.GetItemId(); // ← 後で作る
                if (obtainedItemIds.Contains(id))
                {
                    Destroy(item.gameObject);
                }
            }
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;

        K_NotesClick.isOpened = false;

        // 再度マップに戻った時にフェードが実行されるために毎回取り直す
        fadeImage = null;

        GameObject fadeObj = GameObject.Find("Fade");
        if (fadeObj != null)
        {
            fadeImage = fadeObj.GetComponent<Image>();
        }

        if (fadeImage != null)
        {
            // 念のため有効化
            fadeImage.gameObject.SetActive(true);
            fadeImage.raycastTarget = true;

            Time.timeScale = 1f;  // 追加

            StopAllCoroutines();     // ← 重要
            StartCoroutine(FadeIn());
        }
        /*
        // シーン内の fadeImage を探す
        fadeImage = GameObject.Find("Fade")?.GetComponent<Image>();

        if (fadeImage != null)
            StartCoroutine(FadeIn());*/
    }

    public void ResetGameData()
    {
        obtainedItemIds.Clear();
        unlockedItemIds.Clear();
        defeatedEnemyIds.Clear();
        destroyedObjectIds.Clear();

        hasSavedPlayerPosition = false;
        hasSavedBattery = false;

        savedBattery = 0f;

        K_NotesClick.isOpened = false;

        Debug.Log("データを初期値にしました(セーブデータは残ってるよ)");
    }

    public void ObtainItem(string itemId, Interect.ItemType type)
    {
        if (!string.IsNullOrEmpty(itemId))
        {
            obtainedItemIds.Add(itemId);
        }

        if (OwnedItemsData.Instance != null)
        {
            OwnedItemsData.Instance.Add(type);
        }

        ShowItemMessage("てがかりを手に入れました");

        if (SEManager.Instance != null)
        {
            SEManager.Instance.Play(SEType.BatteryGet, 0.2f);
        }
    }

    public void SetFadeImage(Image img)
    {
        fadeImage = img;
    }

    IEnumerator FadeIn()
    {
        if (fadeImage == null)
        {
            yield break;
        }

        float timer = 0f;
        Color color = fadeImage.color;

        // 最初は真っ黒にする
        color.a = 1f;
        fadeImage.color = color;

        while (timer < fadeDuration)
        {

            //timer += Time.deltaTime;
            timer += Time.unscaledDeltaTime;   // ここを変更
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;

        // 追加
        fadeImage.raycastTarget = false;

    }

    // タイトルやリスタート用：完全初期化＋シーン移動
    public void ResetAllAndLoad(string sceneName)
    {
        Time.timeScale = 1f;

        // ゲームデータ初期化
        ResetGameData();

        // 所持アイテム初期化
        if (OwnedItemsData.Instance != null)
        {
            OwnedItemsData.Instance.ResetData();
        }

        SceneManager.LoadScene(sceneName);
    }

    // タイトル用：ロードしてからデータ読み込み
    public void LoadGameFromTitle(string sceneName)
    {
        Time.timeScale = 1f;

        // シーンロード後に実行する処理を登録
        SceneManager.sceneLoaded += OnLoadAfterScene;

        SceneManager.LoadScene(sceneName);
    }

    private void OnLoadAfterScene(Scene scene, LoadSceneMode mode)
    {
        // 一回だけ実行
        SceneManager.sceneLoaded -= OnLoadAfterScene;

        Load();

        if (OwnedItemsData.Instance != null)
        {
            OwnedItemsData.Instance.Load();
        }
    }
}
