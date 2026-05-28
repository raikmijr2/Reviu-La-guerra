using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManagerScript : MonoBehaviour
{
    public static GameManagerScript instance;
    public Image panel;
    public Image overlay;

    public float maxHealth = 100f;
    private float currentHealth;
    public float regenRate = 5f;
    public float regenDelay = 10f;
    private float timeSinceLastDamage;
    public float panelMaxAlpha = 0.25f;
    public float overlayMaxAlpha = 1f;

    public List<ZombieScript> zombies;
    public AudioClip fewZombiesAudio;
    public int fewZombiesThreshold = 4;
    private bool fewZombiesAudioPlayed = false;
    private AudioSource audioSource;

    public AudioClip lowHealthAudio;
    private AudioSource lowHealthAudioSource;
    

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        lowHealthAudioSource = gameObject.AddComponent<AudioSource>();
        lowHealthAudioSource.clip = lowHealthAudio;
        lowHealthAudioSource.loop = true;
        currentHealth = maxHealth;
        timeSinceLastDamage = regenDelay;
        UpdateAlpha();
    }

    public void ReceiveDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateAlpha();

        if (currentHealth <= 0)
        {
            SceneManager.LoadScene("Final");
            return;
        }

        timeSinceLastDamage = 0f;
    }

    private void UpdateAlpha()
    {
        float t = 1f - (currentHealth / maxHealth);
        SetAlpha(panel, t * panelMaxAlpha);
        SetAlpha(overlay, t * overlayMaxAlpha);
        UpdateLowHealthAudio();
    }

    private void UpdateLowHealthAudio()
    {
        if (lowHealthAudio == null) return;
        if (currentHealth <= 25f && !lowHealthAudioSource.isPlaying)
            lowHealthAudioSource.Play();
        else if (currentHealth > 25f && lowHealthAudioSource.isPlaying)
            lowHealthAudioSource.Stop();
    }

    private void SetAlpha(Image img, float alpha)
    {
        if (img == null) return;
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    public void OnZombieDied()
    {
        if (fewZombiesAudioPlayed) return;
        int alive = zombies.FindAll(z => z != null).Count;
        if (alive <= fewZombiesThreshold)
        {
            fewZombiesAudioPlayed = true;
            if (audioSource != null && fewZombiesAudio != null)
                audioSource.PlayOneShot(fewZombiesAudio);
        }
    }

    void Update()
    {
        timeSinceLastDamage += Time.deltaTime;
        if (timeSinceLastDamage >= regenDelay && currentHealth < maxHealth)
        {
            currentHealth = Mathf.Min(currentHealth + regenRate * Time.deltaTime, maxHealth);
            UpdateAlpha();
        }
    }
}
