using UnityEngine;

public class ItemResetDebug : MonoBehaviour
{
    public string itemID = "Item_A";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            PlayerPrefs.DeleteKey(itemID);
            PlayerPrefs.Save();

            Debug.Log($"{itemID} ‚ðƒŠƒZƒbƒg‚µ‚Ü‚µ‚½");
        }
    }
}
