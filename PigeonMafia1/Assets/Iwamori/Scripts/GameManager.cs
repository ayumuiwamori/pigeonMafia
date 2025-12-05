using UnityEngine;

public class GameManager : MonoBehaviour
{
    [System.Obsolete]
    void Start()
    {
        // シーン内に存在する全ての Item コンポーネントを探して初期化する
        Interect[] items = FindObjectsOfType<Interect>();
        foreach (Interect item in items)
        {
            item.Initialize();
        }
    }
}
