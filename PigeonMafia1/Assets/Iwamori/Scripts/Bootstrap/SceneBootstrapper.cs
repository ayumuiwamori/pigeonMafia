using UnityEngine;

/// <summary>
/// シーン起動後に InteractionHandler へサービスを注入する
/// </summary>
public class SceneBootstrapper : MonoBehaviour
{
    void Start()
    {
        GameBootstrapper.InjectServices();
    }
}
