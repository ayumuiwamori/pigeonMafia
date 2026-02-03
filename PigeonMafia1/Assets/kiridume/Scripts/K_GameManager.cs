using UnityEngine;

public class K_GameManager : MonoBehaviour
{
    public AudioClip stageBGM;

    void Start()
    {
        K_BGMManager.Instance.PlayBGM(stageBGM, 0.4f);
    }

    void Update()
    {

    }
}
