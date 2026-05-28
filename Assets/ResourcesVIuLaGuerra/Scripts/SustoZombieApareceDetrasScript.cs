using UnityEngine;

public class SustoZombieApareceDetrasScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject zombiePrefab;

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
            Destroy(gameObject);
        }
    }
}
