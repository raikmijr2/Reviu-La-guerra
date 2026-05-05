using UnityEngine;
using System.Collections;
using Oculus.Interaction; // Para Grabbable

public class Gun : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject bulletPrefab;
    public Transform muzzleTransform;

    [Header("Ajustes de disparo")]
    public float muzzleVelocity = 20f;
    public float fireRate = 0.25f;

    [Header("Efectos opcionales")]
    public AudioSource fireAudio;
    public ParticleSystem muzzleFlash;

    private bool canFire = true;
    private bool isGrabbed = false;
    private Grabbable grabbable;

    void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        if (grabbable != null)
        {
            grabbable.WhenPointerEventRaised += OnPointerEvent;
        }
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        // Detectar cuando el arma se agarra o se suelta
        if (evt.Type == PointerEventType.Select)
            isGrabbed = true;
        else if (evt.Type == PointerEventType.Unselect)
            isGrabbed = false;
    }

    void Update()
    {
        // Solo permitir disparar si el arma está agarrada
        if (!isGrabbed)
            return;

        bool rightTrigger = OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger);
        bool leftTrigger = OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger);

        if (rightTrigger || leftTrigger)
        {
            Fire();
        }
    }

    public void Fire()
    {
        if (!canFire || bulletPrefab == null || muzzleTransform == null)
            return;

        StartCoroutine(FireRoutine());
    }

    private IEnumerator FireRoutine()
    {
        canFire = false;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (fireAudio != null)
            fireAudio.Play();

        // Instanciar la bala
        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzleTransform.position,
            muzzleTransform.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = muzzleTransform.forward * muzzleVelocity;
        }

        yield return new WaitForSeconds(fireRate);
        canFire = true;
    }
}


