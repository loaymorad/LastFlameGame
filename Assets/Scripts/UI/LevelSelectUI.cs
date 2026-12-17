using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelSelectUI : MonoBehaviour
{
    // Scene names must match the files in Assets/Scenes exactly.
    public string[] scenes = { "Level1_FirstSpark", "Level2_Ruins", "Level3_Beacon" };
    public TMP_Text[] labels;

    public Color normal = new Color(0.6f, 0.45f, 0.25f);   // dim brown
    public Color selected = new Color(1f, 0.64f, 0.12f);     // bright orange
    public Color unavailable = new Color(0.25f, 0.25f, 0.25f);  // grey

    int index;   // which level is highlighted

    void Start()
    {
        Refresh();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        // Move right (D or right arrow)
        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            index = (index + 1) % scenes.Length;
            Refresh();
        }

        // Move left (A or left arrow). The extra + Length avoids a negative number.
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            index = (index - 1 + scenes.Length) % scenes.Length;
            Refresh();
        }

        // Start the chosen level (only if it is really in the build).
        if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame)
        {
            if (Application.CanStreamedLevelBeLoaded(scenes[index]))
                SceneLoader.Load(scenes[index]);
        }

        // Back to the main menu.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            SceneLoader.Load("MainMenu");
    }

    // Repaint the three labels.
    void Refresh()
    {
        for (int i = 0; i < labels.Length; i++)
        {
            bool exists = Application.CanStreamedLevelBeLoaded(scenes[i]);

            if (!exists)
                labels[i].color = unavailable;
            else if (i == index)
                labels[i].color = selected;
            else
                labels[i].color = normal;

            labels[i].fontStyle = (i == index) ? FontStyles.Bold : FontStyles.Normal;
        }
    }
}