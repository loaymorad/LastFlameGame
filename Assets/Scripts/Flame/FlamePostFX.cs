using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlamePostFX : MonoBehaviour
{
    public Volume volume;
    public FlameSystem flame;
    public Beacon beacon;
    public float vignetteMax = 0.6f;
    public float vignetteMin = 0.35f;

    Vignette vignette;

    void Start()
    {
        if (volume == null) volume = GetComponent<Volume>();
        if (flame == null) flame = FindFirstObjectByType<FlameSystem>();
        if (beacon == null) beacon = FindFirstObjectByType<Beacon>();
        if (volume != null) volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        if (vignette == null) return;
        if (beacon != null && beacon.IsIgnited)
        {
            vignette.intensity.value = 0.25f;
            return;
        }
        if (flame == null) return;
        vignette.intensity.value = Mathf.Lerp(vignetteMax, vignetteMin, flame.Energy / 100f);
    }
}