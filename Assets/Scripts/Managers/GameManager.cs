using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// The five situations the game can be in.
public enum GameState { Menu, Playing, Paused, GameOver, Win }

public class GameManager : MonoBehaviour
{
    // One shared copy that any script can reach: GameManager.I
    public static GameManager I { get; private set; }

    // What the game is doing right now.
    public GameState State { get; private set; } = GameState.Menu;

    // Other scripts (pause menu, game over screen) listen to this
    // so they know when to show or hide themselves.
    public event Action<GameState> OnStateChanged;

    // Unity runs this by itself before any scene loads,
    // so we never have to drag the manager into a scene.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateIfMissing()
    {
        if (I == null)
        {
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }
    }

    void Awake()
    {
        // If a manager already exists, this extra one is not needed.
        if (I != null)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);   // survive scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (I == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Every time a new scene opens, decide the starting state.
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isMenuScene = scene.name == "MainMenu" || scene.name == "LevelSelect";

        if (isMenuScene)
            SetState(GameState.Menu);
        else
            SetState(GameState.Playing);
    }

    // The one way to change state. It also freezes or unfreezes time.
    public void SetState(GameState newState)
    {
        State = newState;

        // Only Pause and Game Over freeze time. Win keeps running so the beacon fire still moves.
        Time.timeScale = (newState == GameState.Paused || newState == GameState.GameOver) ? 0f : 1f;

        OnStateChanged?.Invoke(newState);
    }
}