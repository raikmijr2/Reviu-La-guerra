using UnityEngine;
using System.Collections;

public class TargetAnimated : MonoBehaviour
{
    [Header("Puntos por impacto")]
    public int points = 10;

    [Header("Animator")]
    public Animator animator;

    private Rigidbody rb;
    private bool hit = false;
    private Vector3 initialPosition;
    private Quaternion initialRotation;

    [Header("Reinicio tras impacto")]
    public float resetDelay = 10f; // tiempo antes de reiniciar la animación

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (animator == null)
            animator = GetComponent<Animator>();

        // Guardar posición inicial para reinicio
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet") && !hit)
        {
            hit = true;

            // Desactivar la animación para que la física actúe
            if (animator != null)
                animator.enabled = false;

            // Aplicar impulso
            if (rb != null)
            {
                rb.isKinematic = false;
                Vector3 forceDir = -collision.contacts[0].normal;
                rb.AddForce(forceDir * 20f, ForceMode.Impulse);
            }

            // Sumar puntos
            if (ScoreManagerTMP.Instance != null)
                ScoreManagerTMP.Instance.AddPoints(points);

            // Iniciar el reinicio automático
            StartCoroutine(ResetAfterDelay());
        }
    }

    private IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(resetDelay);

        // Desactivar física
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Volver a la posición inicial
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        // Reactivar animación y reiniciar el ciclo desde el inicio
        if (animator != null)
        {
            animator.enabled = true;
            animator.Play(animator.GetCurrentAnimatorStateInfo(0).fullPathHash, -1, 0f); // 👈 Reinicia en frame 0
        }

        // Permitir nuevos impactos
        hit = false;
    }
}
