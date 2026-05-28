using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class UIButtonSoundScript : MonoBehaviour
{
    public AudioClip clickClip;
    public AudioMixerGroup mixerGroup;
    [Range(0.8f, 1.2f)]
    public float pitchVariation = 0.05f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (mixerGroup != null)
            audioSource.outputAudioMixerGroup = mixerGroup;

        foreach (Button btn in GetComponentsInChildren<Button>(true))
        {
            if (btn.GetComponent<UIButtonSoundOverride>() == null)
                btn.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        if (clickClip == null) return;
        audioSource.pitch = Random.Range(1f - pitchVariation, 1f + pitchVariation);
        audioSource.PlayOneShot(clickClip);
    }
}
