using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundOverride : MonoBehaviour
{
    public AudioClip overrideClip;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponentInParent<UIButtonSoundScript>()?.GetComponent<AudioSource>();
        GetComponent<Button>().onClick.AddListener(PlayOverride);
    }

    private void PlayOverride()
    {
        if (overrideClip == null || audioSource == null) return;
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(overrideClip);
    }
}
