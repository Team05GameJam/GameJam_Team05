using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MainMenuMovement : MonoBehaviour
{

    [SerializeField] private GameObject SettingsPanel;
    [SerializeField] private GameObject CreditsPanel;
    [SerializeField] private GameObject MainMenuPanel;


    public void Start()
    {
        MainMenuPanel.SetActive(true);
        SettingsPanel.SetActive(false);
        CreditsPanel.SetActive(false);
    }


    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
        SceneManager.LoadScene("UI", LoadSceneMode.Additive);        
    }

    public void ToggleSettings()
    {
        MainMenuPanel.SetActive(!MainMenuPanel.activeSelf);
        SettingsPanel.SetActive(!SettingsPanel.activeSelf);
    }

    public void ToggleCredits()
    {
        MainMenuPanel.SetActive(!MainMenuPanel.activeSelf);
        CreditsPanel.SetActive(!CreditsPanel.activeSelf);
    }


    public void QuitGame()
    {
        Debug.Log("Exit Pressed");
        Application.Quit();
    }

}
