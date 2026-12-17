using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneLoader
{
    public static void Load(string sceneName)
    {
        // Use the fade if it exists, otherwise just load straight away.
        if (ScreenFader.I != null)
        {
            ScreenFader.I.LoadScene(sceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }

    public static void ReloadCurrent()
    {
        Load(SceneManager.GetActiveScene().name);
    }
}