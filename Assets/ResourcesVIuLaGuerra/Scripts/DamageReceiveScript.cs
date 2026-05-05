using UnityEngine;

public class DamageReceiveScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float maxLife = 3f;
    private float currentLife;
    void Start()
    {
        currentLife = maxLife;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ReceiveDamage(float damage)
    {
        currentLife -= damage;
        if (currentLife <= 0)
        {
            Destroy(gameObject);
        }
    }
}
