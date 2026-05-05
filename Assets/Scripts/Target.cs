using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Puntos por impacto")]
    public int points = 10;

    void OnCollisionEnter(Collision collision)
    {
        // Si la bala impacta
        if (collision.gameObject.CompareTag("Bullet"))
        {
            if (ScoreManagerTMP.Instance != null)
                ScoreManagerTMP.Instance.AddPoints(points);
        }
    }
}


