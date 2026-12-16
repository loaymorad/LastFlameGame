using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public GameObject mainPanel;       // title + the three buttons
    public GameObject controlsPanel;   // the list of controls

    // Which scene Play should open. We'll change this to "LevelSelect" in Stage 2.
    public string firstScene = "SampleScene";

    public void OnPlay()
    {
        SceneLoader.Load(firstScene);
    }

    public void OnControls()
    {
        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void OnBack()
    {
        controlsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void OnQuit()
    {
        Application.Quit();

#if UNITY_EDITOR
        // Application.Quit does nothing inside the editor,
        // so we stop Play mode by hand when testing.
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}