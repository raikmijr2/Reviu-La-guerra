using UnityEngine;

public class SustoZombieApareceDetrasScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject zombiePrefab;
    public GameObject colliderTrigger;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zombiePrefab.SetActive(true);
            colliderTrigger.SetActive(true);
            Destroy(gameObject);
        }
    }
}
