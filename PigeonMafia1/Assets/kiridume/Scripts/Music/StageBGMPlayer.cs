using UnityEngine;

public class StageBGMPlayer : MonoBehaviour
{
    [SerializeField] AudioClip stageBGM;

    void Start()
    {
        if (K_BGMManager.Instance != null && stageBGM != null)
        {
            K_BGMManager.Instance.PlayBGM(stageBGM);
        }
    }
}
