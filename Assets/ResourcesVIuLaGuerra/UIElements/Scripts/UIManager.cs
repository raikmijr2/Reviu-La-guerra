using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject controlsPanel;
    public GameObject creditsPanel;
    public GameObject historicPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        DisableAllPanels();
        mainMenuPanel.SetActive(true);
    }

    public void ShowOptions()
    {
        DisableAllPanels();
        optionsPanel.SetActive(true);
    }

    public void ShowControls()
    {
        DisableAllPanels();
        controlsPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        DisableAllPanels();
        creditsPanel.SetActive(true);
    }

    public void ShowHistoric()
    {
        DisableAllPanels();
        historicPanel.SetActive(true);
    }

    public void StartCampaign()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void ContinueGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private void DisableAllPanels()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        creditsPanel.SetActive(false);
        historicPanel.SetActive(false);
    }
}