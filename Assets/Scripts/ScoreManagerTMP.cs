using UnityEngine;
using TMPro;  // 👈 Importante para usar TextMeshProUGUI

public class ScoreManagerTMP : MonoBehaviour
{
    public static ScoreManagerTMP Instance; // patrón singleton

    [Header("UI")]
    public TextMeshProUGUI scoreText;  // 👈 ahora usamos TMP en vez de Text

    private int score = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateScoreUI();
    }

    public void AddPoints(int points)
    {
        score += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "PUNTOS: " + score;
    }

    public void ResetScore()
    {
        score = 0;
        UpdateScoreUI();
    }
}

