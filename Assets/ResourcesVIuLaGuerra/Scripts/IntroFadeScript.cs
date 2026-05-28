using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroFadeScript : MonoBehaviour
{
    public Image fadePanel;
    public float fadeDuration = 2f;

    public AudioClip firstClip;
    public AudioClip secondClip;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        Color c = fadePanel.color;
        c.a = 1f;
        fadePanel.color = c;

        if (firstClip != null)
        {
            audioSource.clip = firstClip;
            audioSource.Play();
            yield return new WaitForSeconds(firstClip.length);
        }

        if (secondClip != null)
        {
            audioSource.clip = secondClip;
            audioSource.Play();
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Clamp01(1f - (elapsed / fadeDuration));
            fadePanel.color = c;
            yield return null;
        }

        c.a = 0f;
        fadePanel.color = c;
    }
}
