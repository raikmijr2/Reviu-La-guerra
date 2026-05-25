using UnityEngine;
using TMPro;

public class FinalScreenUI : MonoBehaviour
{
    public TMP_Text titleText;

    private void Start()
    {
        if (GameResult.playerWon)
        {
            titleText.text = "VICTÒRIA";
        }
        else
        {
            titleText.text = "DERROTA";
        }
    }

    public void TornarMenu()
    {
        GameResult.playerWon = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("UIProva");
    }   
    public void tornarPartida()
    {
        GameResult.playerWon = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
    public void sortirJoc()
    {
        Application.Quit();
    }
}