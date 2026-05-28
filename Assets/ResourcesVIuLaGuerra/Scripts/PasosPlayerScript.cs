using UnityEngine;
using UnityEngine.Audio;

public class PasosPlayerScript : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip[] stepClips;

    [Header("Settings")]
    public float minSpeed = 0.3f;
    [Range(0.5f, 2f)]
    public float speedMultiplier = 1f;

    [Header("Audio Mixer")]
    public AudioMixerGroup outputMixerGroup;

    private AudioSource audioSource;
    private float stepTimer = 0f;
    private float currentClipLength = 0f;
    private Vector3 lastPosition;

    void Start()
    {
        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        if (outputMixerGroup != null)
            audioSource.outputAudioMixerGroup = outputMixerGroup;

        lastPosition = transform.position;
    }

    void Update()
    {
        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        float speed = delta.magnitude / Time.deltaTime;
        lastPosition = transform.position;

        if (speed < minSpeed)
        {
            stepTimer = 0f;
            return;
        }

        // a mas velocidad, el clip se acorta proporcionalmente
        float t = Mathf.InverseLerp(minSpeed, 3f, speed);
        float interval = currentClipLength / Mathf.Lerp(speedMultiplier * 0.75f, speedMultiplier * 1.25f, t);

        stepTimer += Time.deltaTime;
        if (stepTimer >= interval)
        {
            stepTimer = 0f;
            PlayStep();
        }
    }

    private void PlayStep()
    {
        if (stepClips == null || stepClips.Length == 0) return;
        AudioClip clip = stepClips[Random.Range(0, stepClips.Length)];
        currentClipLength = clip.length;
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
    }
}
