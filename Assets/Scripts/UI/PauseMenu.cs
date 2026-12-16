using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;   // the dark screen with PAUSED and the buttons

    void Start()
    {
        // Hidden until the game is actually paused.
        panel.SetActive(false);

        // "Tell me when the game state changes."
        GameManager.I.OnStateChanged += OnStateChanged;
    }

    void OnDestroy()
    {
        if (GameManager.I != null)
            GameManager.I.OnStateChanged -= OnStateChanged;
    }

    void Update()
    {
        // No keyboard connected, nothing to check.
        if (Keyboard.current == null)
            return;

        // Only react in the frame Esc was pressed.
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
            return;

        if (GameManager.I.State == GameState.Playing)
            GameManager.I.SetState(GameState.Paused);
        else if (GameManager.I.State == GameState.Paused)
            Resume();
    }

    // Show the panel only while we are paused.
    void OnStateChanged(GameState newState)
    {
        panel.SetActive(newState == GameState.Paused);
    }

    public void Resume()
    {
        GameManager.I.SetState(GameState.Playing);
    }

    public void ToMenu()
    {
        SceneLoader.Load("MainMenu");
    }
}