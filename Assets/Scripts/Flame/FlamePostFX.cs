using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlamePostFX : MonoBehaviour
{
    public Volume volume;
    public FlameSystem flame;
    Vignette vignette;

    void Start()
    {
        if (volume == null) volume = GetComponent<Volume>();
        if (flame == null) flame = FindFirstObjectByType<FlameSystem>();
        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        if (vignette == null || flame == null) return;
        vignette.intensity.value = Mathf.Lerp(0.6f, 0.35f, flame.Energy / 100f);  // closes in as the flame dies
    }
}