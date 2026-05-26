using UnityEngine;

public class AudioOnTouch : MonoBehaviour
{
    public AudioClip clip;
    private AudioSource audioSource;
    private bool hasPlayed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPlayed)
        if (clip != null)
        {
            hasPlayed = true;
            audioSource.PlayOneShot(clip);
            Destroy(gameObject, clip.length);
        }
    
    }

}
