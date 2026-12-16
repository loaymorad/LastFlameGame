using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlamePostFX : MonoBehaviour
{
    public Volume volume;
    public FlameSystem flame;
    Vignette vignette;
    public float vignetteMax = 0.6f;
    public float vignetteMin = 0.35f;

    void Start()
    {
        if (volume == null) volume = GetComponent<Volume>();
        if (flame == null) flame = FindFirstObjectByType<FlameSystem>();
        volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        if (vignette == null || flame == null) return;
        vignette.intensity.value = Mathf.Lerp(vignetteMax, vignetteMin, flame.Energy / 100f);
    }
}