using Oculus.Interaction;
using UnityEngine;


public class MagazineScript : MonoBehaviour
{

    public int bullets = 10;
    public int maxBullets = 10;

    public bool isGrabbed = false;
    public bool isInserted = false; 


    [HideInInspector]
    public GrabInteractable grabInteractable;
    public Rigidbody rb;
    [HideInInspector]
    public bool isOnGround = false;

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
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.WhenStateChanged -= OnGrabStateChanged;
        }
    }

    void Update()
    {
        
    }

    private void OnGrabStateChanged(InteractableStateChangeArgs args)
    {
        isGrabbed = args.NewState == InteractableState.Select;
        
    }

    public void disminuirBalas()
    {
        if (bullets > 0)
            bullets--;
    }
    public void DisableGrab()
    {
        if (grabInteractable != null)
        {
            
            grabInteractable.enabled = false;
        }
    }
    public void EnableGrab()
    {
        if (grabInteractable != null)
        {
            
            grabInteractable.enabled = true;
        }
    }
    public void ForceRelease()
    {
        if (grabInteractable != null)
        {
            grabInteractable.enabled = false;
            grabInteractable.enabled = true;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = false;
        }
    }
}



