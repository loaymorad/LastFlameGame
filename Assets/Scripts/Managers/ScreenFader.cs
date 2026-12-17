using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScreenFader : MonoBehaviour
{
    // One shared copy: ScreenFader.I
    public static ScreenFader I { get; private set; }

    CanvasGroup group;   // lets us fade the whole black screen in and out

    // Unity runs this before the first scene, so the fader always exists.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateIfMissing()
    {
        if (I == null)
            new GameObject("ScreenFader").AddComponent<ScreenFader>();
    }

    void Awake()
    {
        I = this;
        DontDestroyOnLoad(gameObject);   // must survive the scene change

        // Build a full-screen black canvas drawn on top of everything.
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        group = gameObject.AddComponent<CanvasGroup>();

        GameObject blackObject = new GameObject("Black");
        blackObject.transform.SetParent(transform, false);

        Image black = blackObject.AddComponent<Image>();
        black.color = Color.black;

        // Stretch the black image over the whole screen.
        RectTransform rect = black.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // Start fully black. Each time a scene finishes loading, fade back in.
        group.alpha = 1f;
        group.blocksRaycasts = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (I == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(Fade(0f));   // black -> clear
    }

    // Other scripts call this instead of SceneManager.LoadScene.
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadRoutine(sceneName));
    }

    IEnumerator LoadRoutine(string sceneName)
    {
        yield return Fade(1f);          // fade to black first
        Time.timeScale = 1f;            // make sure the new scene is not frozen
        SceneManager.LoadScene(sceneName);
    }

    // Move the black screen's opacity to the target over half a second.
    IEnumerator Fade(float target)
    {
        group.blocksRaycasts = true;    // no button clicks while fading

        float start = group.alpha;
        const float duration = 0.5f;

        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;          // wait one frame
        }

        group.alpha = target;
        group.blocksRaycasts = target > 0.5f;   // only block clicks while mostly black
    }
}