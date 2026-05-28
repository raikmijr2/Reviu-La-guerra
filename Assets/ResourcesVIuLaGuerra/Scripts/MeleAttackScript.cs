using Oculus.Interaction;
using System.Collections;
using UnityEngine;

public class MeleAttackScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool isGrabbed = false;
    public bool isInserted = false;
    private GrabInteractable grabInteractable;
    public Rigidbody rb;
    [HideInInspector]
    public bool isGrounded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;

        grabInteractable = GetComponent<GrabInteractable>();
        if (grabInteractable == null)
            grabInteractable = GetComponentInChildren<GrabInteractable>(true);

        if (grabInteractable != null)
        {
            grabInteractable.WhenStateChanged += OnGrabStateChanged;

            isGrabbed = grabInteractable.State == InteractableState.Select;
        }

        Collider ownCollider = GetComponent<Collider>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (ownCollider != null && playerObj != null)
        {
            foreach (Collider c in playerObj.GetComponentsInChildren<Collider>(true))
                Physics.IgnoreCollision(ownCollider, c);
        }
    }

    private void OnGrabStateChanged(InteractableStateChangeArgs args)
    {
        isGrabbed = args.NewState == InteractableState.Select;

    }

    public void ForceRelease()
    {
        if (grabInteractable != null)
        {
            grabInteractable.enabled = false;
            grabInteractable.enabled = true;
        }
    }


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!isGrabbed) return;
        if (other.CompareTag("Zombie"))
        {
            ZombieScript zombie = other.GetComponent<ZombieScript>();
            if (zombie != null)
            {
                zombie.TakeDamage(1);
            }
        }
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
}
