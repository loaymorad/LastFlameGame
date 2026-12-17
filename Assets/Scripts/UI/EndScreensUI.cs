using UnityEngine;

public class EndScreensUI : MonoBehaviour
{
    public GameObject gameOverPanel;
    public GameObject winPanel;

    PlayerHealth health;

    void Start()
    {
        // Both screens stay hidden until something happens.
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);

        // Listen for state changes (Win comes from the beacon).
        GameManager.I.OnStateChanged += OnStateChanged;

        // Listen for the player dying (Game Over comes from the health script).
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

    // The player's health reached zero.
    void HandleDied()
    {
        GameManager.I.SetState(GameState.GameOver);
    }

    // Show the right screen for the new state.
    void OnStateChanged(GameState newState)
    {
        gameOverPanel.SetActive(newState == GameState.GameOver);
        winPanel.SetActive(newState == GameState.Win);
    }

    // ----- Button actions -----

    public void Retry() { CheckpointManager.I.Respawn(); }
    public void PlayAgain() { SceneLoader.ReloadCurrent(); }
    public void ToMenu() { SceneLoader.Load("MainMenu"); }

    // ----- Testing helpers: right-click the component title in Play mode -----

    [ContextMenu("Test Game Over")]
    void TestGameOver() { GameManager.I.SetState(GameState.GameOver); }

    [ContextMenu("Test Win")]
    void TestWin() { GameManager.I.SetState(GameState.Win); }
}