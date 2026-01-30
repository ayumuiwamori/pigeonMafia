using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SEPlayer : MonoBehaviour
{
    [SerializeField] AudioClip[] audioClips;
    AudioSource audioSource;
    int seNo;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySE()
    {
        audioSource.PlayOneShot(audioClips[seNo]);
        seNo = (seNo + 1) % audioClips.Length;

    }
}

