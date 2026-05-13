using UnityEngine;

public class BeltMeleScript : MonoBehaviour
{
    public Transform slotMelee;
    public Transform slotGun;
    private MeleAttackScript mele;
    private GunScript gunScript;

    private void Update()
    {

        if (mele != null && mele.isGrabbed)
        {
            mele.transform.SetParent(null);
            mele.isInserted = false;
            mele.rb.isKinematic = false;
            mele = null;
        }else if (gunScript != null && gunScript.grabInteractable != null && gunScript.grabInteractable.State == Oculus.Interaction.InteractableState.Select)
        {
            gunScript.enabled = true;
            gunScript.ResetShootPoint();
            gunScript.transform.SetParent(null);
            gunScript.isInserted = false;
            gunScript.rb.isKinematic = false;
            gunScript = null;
        }

    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Melee"))
        {
            MeleAttackScript knive = other.GetComponent<MeleAttackScript>();
            if (knive != null && mele == null && !knive.isGrabbed && !knive.isInserted && !knive.isGrounded)
            {
                mele = knive;
                knive.transform.SetParent(slotMelee, true);
                knive.transform.localScale = Vector3.one;
                knive.transform.position = slotMelee.position;
                knive.transform.rotation = slotMelee.rotation;
                knive.isInserted = true;
                knive.rb.isKinematic = true;
            }
        } if (other.CompareTag("Gun"))
        {
            GunScript gun = other.GetComponent<GunScript>();
            if (gun != null &&  gunScript == null && !gun.isGrabbed && !gun.isInserted && !gun.isGrounded)
            {
                gunScript = gun;
                gun.transform.SetParent(slotGun, true);
                gun.transform.localScale = Vector3.one;
                gun.transform.position = slotGun.position;
                gun.transform.rotation = slotGun.rotation * Quaternion.Euler(170, 0, 0);
                gun.isInserted = true;
                gun.rb.isKinematic = true;
                gun.enabled = false;
            }
        }
    }
    
}
