using UnityEngine;
using System.Collections;

public class BatteryGetUI : MonoBehaviour
{
    public GameObject batteryGetText;
    public float displayTime = 2f;

    void Start()
    {
        batteryGetText.SetActive(false);
    }

    public void Show()
    {
        StopAllCoroutines();
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        batteryGetText.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        batteryGetText.SetActive(false);
    }
}
