using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreensUI : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject winPanel;

    public TMP_Text winText;        // the sentence on the win screen
    public GameObject nextButton;   // "Next Level" button

    // The order of the levels. Names must match the scene files exactly.
    public string[] levelOrder = { "Level1_FirstSpark", "Level2_Ruins", "Level3_Beacon" };

    PlayerHealth health;

    void Start()
    {
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);

        GameManager.I.OnStateChanged += OnStateChanged;

        health = FindFirstObjectByType<PlayerHealth>();
        if (health != null)
            health.OnDied += HandleDied;
    }

    void OnDestroy()
    {
        if (GameManager.I != null)
            GameManager.I.OnStateChanged -= OnStateChanged;

        if (health != null)
            health.OnDied -= HandleDied;
    }

    void HandleDied()
    {
        GameManager.I.SetState(GameState.GameOver);
    }

    // Which level are we in right now? (-1 if this scene is not in the list)
    int CurrentIndex()
    {
        return System.Array.IndexOf(levelOrder, SceneManager.GetActiveScene().name);
    }

    // Is there a level after this one that can really be opened?
    bool HasNextLevel()
    {
        int next = CurrentIndex() + 1;
        return next < levelOrder.Length && Application.CanStreamedLevelBeLoaded(levelOrder[next]);
    }

    void OnStateChanged(GameState newState)
    {
        gameOverPanel.SetActive(newState == GameState.GameOver);
        winPanel.SetActive(newState == GameState.Win);

        if (newState == GameState.Win)
        {
            bool lastLevel = CurrentIndex() >= levelOrder.Length - 1;

            // Only show "Next Level" when there is one to go to.
            nextButton.SetActive(HasNextLevel());

            winText.text = lastLevel
                ? "You didn’t need much light to find your way."
                : "The beacon is lit. A little of the world returns.";
        }
    }

    // ----- Button actions -----

    public void Retry() { CheckpointManager.I.Respawn(); }
    public void PlayAgain() { SceneLoader.ReloadCurrent(); }
    public void ToMenu() { SceneLoader.Load("MainMenu"); }

    public void NextLevel()
    {
        int next = CurrentIndex() + 1;
        if (next < levelOrder.Length)
            SceneLoader.Load(levelOrder[next]);
    }

    // ----- Testing helpers: right-click the component title in Play mode -----

    [ContextMenu("Test Game Over")]
    void TestGameOver() { GameManager.I.SetState(GameState.GameOver); }

    [ContextMenu("Test Win")]
    void TestWin() { GameManager.I.SetState(GameState.Win); }
}