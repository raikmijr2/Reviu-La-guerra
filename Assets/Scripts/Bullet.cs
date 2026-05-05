using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float lifeTime = 5f;
    public GameObject hitEffectPrefab;

    [Header("Impact Settings")]
    public float impactForce = 50f;

    [Header("Audio")]
    public AudioClip metalHitClip; // 🎵 Sonido al golpear metal
    public float volume = 0.8f;    // Volumen del sonido

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // 💥 Aplicar impulso físico si el objeto tiene Rigidbody
        Rigidbody targetRb = collision.rigidbody;
        if (targetRb != null && !targetRb.isKinematic)
        {
            Vector3 impactDir = -collision.contacts[0].normal;
            targetRb.AddForce(impactDir * impactForce, ForceMode.Impulse);
        }

        // 🎧 Reproducir sonido metálico al impactar
        if (metalHitClip != null)
        {
            // Reproduce el sonido en el punto del impacto
            AudioSource.PlayClipAtPoint(metalHitClip, collision.contacts[0].point, volume);
        }

        // 💨 Efecto visual opcional (chispas, humo, etc.)
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal));
        }

        // Destruir la bala
        Destroy(gameObject);
    }
}



