using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

// セーブデータ用クラス（JSON化される）
[System.Serializable]

class GameSaveData
{
    public List<string> obtainedItemIds; // 取得済みアイテムID
    public List<string> unlockedItemIds; // 解放済みアイテムID

    // プレイヤー位置を追加
    public float playerPosX;
    public float playerPosY;
    public float playerPosZ;

    public float battery; // バッテリー値
}

public class K_GameManager : MonoBehaviour
{
    // シングルトン
    public static K_GameManager _instance;

    // UI
    [Header("UI")]
    public ItemGetMessageUI itemGetMessageUI;

    // プレイヤー状態
    [Header("Player State")]
    public Vector3 savedPlayerPosition; // 保存された位置
    public bool hasSavedPlayerPosition = false; // 保存済みか
    public float savedBattery; // 保存されたバッテリー
    public bool hasSavedBattery = false;

    // 状態管理（セット）
    [Header("Destroyed Objects")]
    public HashSet<string> destroyedObjectIds = new HashSet<string>(); // 消えたオブジェクト

    public string currentEnemyId;
    public HashSet<string> defeatedEnemyIds = new HashSet<string>(); // 倒した敵

    // ↓ ここに追加
    public HashSet<string> unlockedItemIds = new HashSet<string>(); // 解放済み

    public HashSet<string> obtainedItemIds = new HashSet<string>(); // 所持アイテム

    // フェード
    [Header("Fade")]
    [SerializeField] Image fadeImage; // フェード用UI
    [SerializeField] float fadeDuration = 1.5f; // フェード時間

    public void SavePlayerPosition(Transform player)
    {
        savedPlayerPosition = player.position;
        hasSavedPlayerPosition = true;
    }

    public static K_GameManager Instance
    {
        get
        {
            // インスタンスがなければ探す or 作る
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

    // 初期化
    void Awake()
    {
        // シングルトン重複防止
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        // シーンを跨いでも消えない
        DontDestroyOnLoad(gameObject);

        // シーンロード時イベント登録
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // メッセージ表示
    public void ShowItemMessage(string message)
    {
        if (itemGetMessageUI != null)
        {
            itemGetMessageUI.ShowMessage(new string[] { message }, null);
        }
    }

    // ロード
    public void Load()
    {
        // セーブが存在しない場合
        if (!PlayerPrefs.HasKey("GameSave"))
        {
            Debug.Log("セーブデータなし");
            return;
        }

        // JSON読み込み
        string json = PlayerPrefs.GetString("GameSave");
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        // データ復元
        obtainedItemIds = new HashSet<string>(data.obtainedItemIds);
        unlockedItemIds = new HashSet<string>(data.unlockedItemIds);

        // プレイヤー位置復元（実際の移動は別処理）
        savedPlayerPosition = new Vector3(
            data.playerPosX,
            data.playerPosY,
            data.playerPosZ
        );

        hasSavedPlayerPosition = true;

        // バッテリー復元
        savedBattery = data.battery;
        hasSavedBattery = true;

        // シーン内のアイテム削除
        RefreshItemObjects();
    }

    // セーブ
    public void Save()
    {
        GameSaveData data = new GameSaveData();

        // セット → リストに変換
        data.obtainedItemIds = new List<string>(obtainedItemIds);
        data.unlockedItemIds = new List<string>(unlockedItemIds);

        // プレイヤー位置保存
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Vector3 pos = player.transform.position;
            data.playerPosX = pos.x;
            data.playerPosY = pos.y;
            data.playerPosZ = pos.z;
        }

        // バッテリー取得
        PlayerController pc = player.GetComponent<PlayerController>();
        data.battery = pc.GetCurrentBattery();

        // JSON化して保存
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("GameSave", json);
        PlayerPrefs.Save();

        Debug.Log("GameManagerセーブ完了");
    }

    // アイテムの復元（取得済みは削除）
    public void RefreshItemObjects()
    {
        var items = FindObjectsByType<Interect>(FindObjectsSortMode.None);

        foreach (var item in items)
        {
            if (!string.IsNullOrEmpty(item.name))
            {
                string id = item.GetItemId();

                // 取得済みなら削除
                if (obtainedItemIds.Contains(id))
                {
                    Destroy(item.gameObject);
                }
            }
        }
    }

    // シーンロード時処理
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 時間を戻す
        Time.timeScale = 1f;

        // ノートUI状態リセット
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
    }

    // データ初期化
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

    // アイテム取得処理
    public void ObtainItem(string itemId, Interect.ItemType type)
    {
        if (!string.IsNullOrEmpty(itemId))
        {
            obtainedItemIds.Add(itemId);
        }

        if (OwnedItemsData.Instance != null)
        {
            // 所持データに追加
            OwnedItemsData.Instance.Add(type);
        }

        // メッセージ表示
        ShowItemMessage("てがかりを手に入れました");

        if (SEManager.Instance != null)
        {
            // SE再生
            SEManager.Instance.Play(SEType.BatteryGet, 0.2f);
        }
    }

    // フェード画像セット
    public void SetFadeImage(Image img)
    {
        fadeImage = img;
    }

    // フェードイン処理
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

            // TimeScale無視で進行
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

        // 完全透明
        color.a = 0f;
        fadeImage.color = color;

        // クリック防止解除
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
