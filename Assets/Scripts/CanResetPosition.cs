using UnityEngine;
using System.Collections;

public class CanResetPosition : MonoBehaviour
{
    [Header("Tiempo para volver a su posición inicial")]
    public float resetDelay = 10f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Rigidbody rb;
    private bool isReturning = false;

    void Start()
    {
        // Guardar la posición y rotación inicial al iniciar el juego
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si la lata es golpeada por un objeto con tag "Bullet"
        if (collision.gameObject.CompareTag("Bullet"))
        {
            if (!isReturning)
                StartCoroutine(ResetAfterDelay());
        }
    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(resetDelay);

        isReturning = true;

        // Desactivar físicas antes de mover
        rb.isKinematic = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Teletransportar de inmediato a la posición original
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        // Reactivar físicas
        rb.isKinematic = false;
        isReturning = false;
    }
}

