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
}