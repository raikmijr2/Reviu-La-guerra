using UnityEngine.Audio;
using Oculus.Interaction;
using System.Collections;
using UnityEngine;
using UnityEngine.XR;


public class GunScript : MonoBehaviour
{
    [Header("Gun Settings")]
    public float fuerzaBala = 1500f;
    public float fireRate = 0.5f;
    public float reloadTime = 2f;
    public float range = 100f;
    public Transform attachPoint;
    private float fuerzaCargador = 50f;
    [HideInInspector]
    public Rigidbody rb;

    private bool isReloading = false;
    private bool isShooting = false;
    private bool hasFired = false;
    private bool hasBeenGrabbedOnce = false;
    public AudioClip firstGrabAudio;
    public bool isGrabbed = false;
    public bool isInserted = false;

    public MagazineScript currentMagazine;

    [Header("References")]
    public Transform shootPoint;

    [Header("Prefabs")]
    public GameObject muzzlePrefab;
    public GameObject bulletPrefab;
    [Header("Audio Clips")]
    public AudioClip gunAudio;
    public AudioClip insertMagazineAudio;
    public AudioClip ejectMagazineAudio;



    private AudioSource audioSource;

    [Header("Oculus Interaction (Building Blocks)")]
    public GrabInteractable grabInteractable;

    [Header("Trail Settings")]
    public TrailRenderer bulletTrail;
    public ParticleSystem bulletImpact;

    
 
    public bool isGrounded = false;

    [Header("Audio Mixer Groups")]
    public AudioMixerGroup SFX;
    public AudioMixerGroup veus;
    private bool isPlayingChaseClip = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        if (grabInteractable == null)
            grabInteractable = GetComponent<GrabInteractable>();

        if (grabInteractable == null)
            grabInteractable = GetComponentInChildren<GrabInteractable>(true);

        if (grabInteractable == null)
        {
            enabled = false;
            return;
        }
        audioSource.outputAudioMixerGroup = SFX;

    }

    public void TryInsertMagazine()
    {

        if (currentMagazine != null)
        {
            if (audioSource != null && insertMagazineAudio != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(insertMagazineAudio);
                audioSource.pitch = 1f;
            }
            currentMagazine.DisableGrab();
            currentMagazine.isInserted = true;
            currentMagazine.transform.SetParent(attachPoint);
            currentMagazine.transform.localPosition = Vector3.zero;
            currentMagazine.transform.localRotation = Quaternion.identity;
            currentMagazine.GetComponent<Collider>().enabled = false;
            currentMagazine.rb.isKinematic = true;

        }
    }
    public void EjectMagazine()
    {
        if (currentMagazine != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(ejectMagazineAudio);
            currentMagazine.gameObject.transform.SetParent(null);
            currentMagazine.EnableGrab();
            currentMagazine.isInserted = false;
            currentMagazine.rb.isKinematic = false;
            currentMagazine.rb.AddForce(-attachPoint.up * fuerzaCargador);
            currentMagazine.GetComponent<Collider>().enabled = true;
            currentMagazine = null;


        }
    }
    void OnEnable()
    {
        if (grabInteractable != null)
            grabInteractable.WhenStateChanged += OnGrabStateChanged;

        isGrabbed = (grabInteractable != null && grabInteractable.State == InteractableState.Select);
    }

    void OnDisable()
    {
        if (grabInteractable != null)
            grabInteractable.WhenStateChanged -= OnGrabStateChanged;
    }

    private void OnGrabStateChanged(InteractableStateChangeArgs args)
    {
        isGrabbed = (args.NewState == InteractableState.Select);
        if (isGrabbed) isGrounded = false;

        if (isGrabbed && !hasBeenGrabbedOnce)
        {
            hasBeenGrabbedOnce = true;
            if (audioSource != null && firstGrabAudio != null)
            {
                audioSource.outputAudioMixerGroup = veus;
                audioSource.PlayOneShot(firstGrabAudio);
                audioSource.outputAudioMixerGroup = SFX;
            }
        }
    }

    void Update()
    {
        if (grabInteractable == null) return;
        isGrabbed = grabInteractable.State == Oculus.Interaction.InteractableState.Select;
        if (isGrabbed) isGrounded = false;

        if (transform.position.y < -1f)
        {
            Vector3 pos = transform.position;
            pos.y = 0f;
            transform.position = pos;
        }



        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);


        if (OVRInput.GetDown(OVRInput.Button.Two) && isGrabbed)
        {
            EjectMagazine();
        }


        if (rightHand.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerButtonValue))
        {
            if (triggerButtonValue && !hasFired && !isShooting && !isReloading && currentMagazine != null && currentMagazine.bullets > 0 && isGrabbed)
            {
                hasFired = true;
                StartCoroutine(disparar());
            }
            if (!triggerButtonValue)
                hasFired = false;
        }
    }
    private IEnumerator disparar()
    {
        isShooting = true;
        currentMagazine.disminuirBalas();

        RaycastHit hit;

        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, range))
        {
            Debug.Log("Hit: " + hit.collider.name);
            //TrailRenderer trail = Instantiate(bulletTrail, shootPoint.position, Quaternion.identity);
            //StartCoroutine(DrawTrail(trail, hit));

            ZombieScript zombie = hit.collider.GetComponent<ZombieScript>();
            if (zombie != null)
            {
                zombie.TakeDamage(2);
            }


        }

        Debug.DrawRay(shootPoint.position, shootPoint.forward * range, Color.red, 5f);


        if (muzzlePrefab != null)
            Instantiate(muzzlePrefab, shootPoint.position, shootPoint.rotation);

        if (audioSource != null && gunAudio != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(gunAudio);
            audioSource.pitch = 1f;
        }


        yield return new WaitForSeconds(fireRate);
        isShooting = false;
    }

    /* private IEnumerator Recargar()
     {
         audioSource.PlayOneShot(rechargeAudio);
         isReloading = true;
         yield return new WaitForSeconds(reloadTime);

         float balasParaRecargar = Mathf.Min(maxCargador - cargador, maxBalas);
         cargador += balasParaRecargar;
         maxBalas -= balasParaRecargar;

         isReloading = false;
     }*/
    private IEnumerator DrawTrail(TrailRenderer trail, RaycastHit hit)
    {
        float time = 0f;
        Vector3 startPoint = trail.transform.position;
        while (time < 0.5f)
        {
            trail.transform.position = Vector3.Lerp(startPoint, hit.point, time);
            time += Time.deltaTime / trail.time;
            yield return null;
        }
        trail.transform.position = hit.point;
        //Instantiate(bulletImpact, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(trail.gameObject, trail.time);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    } 
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    public void ResetShootPoint()
    {
        shootPoint.localRotation = Quaternion.identity;
        shootPoint.localPosition = shootPoint.localPosition;
        
    }
}