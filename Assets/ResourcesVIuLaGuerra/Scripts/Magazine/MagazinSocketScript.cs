using UnityEngine;

public class MagazinSocketScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GunScript gun;

    void Start()
    {
        gun = GetComponentInParent<GunScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Magazine") )
        {
            if (other.gameObject.GetComponent<MagazineScript>().isGrabbed)
            {
                if (!gun.currentMagazine)
                {
                    gun.currentMagazine = other.gameObject.GetComponent<MagazineScript>();
                gun.TryInsertMagazine();
                }
            }

        }
        
    }
}
