using UnityEngine;

public class BeltScript : MonoBehaviour
{
    public Transform[] slots = new Transform[3];
    public MagazineScript[] magazines = new MagazineScript[3];

    void Update()
    {
        for (int i = 0; i < magazines.Length; i++)
        {
            if (magazines[i] != null && magazines[i].isGrabbed)
            {
                magazines[i].transform.SetParent(null);
                magazines[i].isInserted = false;
                magazines[i].rb.isKinematic = false;
                magazines[i] = null;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Magazine"))
        {
            MagazineScript magazine = other.GetComponent<MagazineScript>();
            if (magazine != null && !magazine.isGrabbed && !magazine.isInserted && !magazine.isOnGround)
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (magazines[i] == null)
                    {
                        Vector3 worldScale = magazine.transform.lossyScale;
                        magazines[i] = magazine;
                        magazine.transform.SetParent(slots[i]);
                        magazine.transform.position = slots[i].position;
                        magazine.transform.rotation = slots[i].rotation;
                        magazine.transform.localScale = new Vector3(
                            worldScale.x / slots[i].lossyScale.x,
                            worldScale.y / slots[i].lossyScale.y,
                            worldScale.z / slots[i].lossyScale.z
                        );
                        magazine.isInserted = true;
                        magazine.rb.isKinematic = true;
                        break;
                    }
                }
            }
        }
    }
}