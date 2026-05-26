using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DesvaneciCamaraFinal : MonoBehaviour
{
    public Image fadePanel;
    public AudioClip clip;
    public float fadeDuration = 2f;
    public float sceneDelay = 10f;
    public string sceneToLoad;

    private AudioSource audioSource;
    private bool triggered = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        float elapsed = 0f;
        Color c = fadePanel.color;
        c.a = 0f;
        fadePanel.color = c;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Clamp01(elapsed / fadeDuration);
            fadePanel.color = c;
            yield return null;
        }

        if (clip != null)
            audioSource.PlayOneShot(clip);

        yield return new WaitForSeconds(sceneDelay);
        SceneManager.LoadScene(sceneToLoad);
    }
}
