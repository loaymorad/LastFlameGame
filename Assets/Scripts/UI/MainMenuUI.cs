using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainPanel;       // title + the buttons
    public GameObject controlsPanel;   // the list of controls
    public GameObject settingsPanel;   // the volume sliders

    public string firstScene = "LevelSelect";

    public void OnPlay()
    {
        SceneLoader.Load(firstScene);
    }

    public void OnControls()
    {
        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void OnSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    // Back works for both sub-screens: hide them and show the main menu.
    public void OnBack()
    {
        controlsPanel.SetActive(false);
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}