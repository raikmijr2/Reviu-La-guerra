using UnityEngine;
using UnityEngine.SceneManagement;

public class DamageReceiveScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private float maxLife = 100f;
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
            SceneManager.LoadScene("Lost");
        }
    }
}
