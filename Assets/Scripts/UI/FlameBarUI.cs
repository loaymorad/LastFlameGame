using UnityEngine;
using UnityEngine.UI;

public class FlameBarUI : MonoBehaviour
{
    public Image fill;            // the bar that shrinks
    public FlameSystem flame;     // Loay's flame, where the energy comes from

    public Color fullColor = new Color(1f, 0.64f, 0.12f);   // warm orange
    public Color lowColor = new Color(0.8f, 0.2f, 0.1f);    // danger red

    void Start()
    {
        // If nobody dragged the flame in, look for it in the scene.
        if (flame == null)
            flame = FindFirstObjectByType<FlameSystem>();

        // No flame in this scene (like the main menu): nothing to show.
        if (flame == null)
            return;

        // "Tell me whenever the energy changes."
        flame.OnEnergyChanged += UpdateBar;

        // Show the current value right away.
        UpdateBar(flame.Energy);
    }

    void OnDestroy()
    {
        // Stop listening when this object goes away.
        if (flame != null)
            flame.OnEnergyChanged -= UpdateBar;
    }

    void UpdateBar(float energy)
    {
        float percent = energy / 100f;           // 0 to 1

        fill.fillAmount = percent;               // how much of the bar is shown
        fill.color = Color.Lerp(lowColor, fullColor, percent);   // red when low
    }
}