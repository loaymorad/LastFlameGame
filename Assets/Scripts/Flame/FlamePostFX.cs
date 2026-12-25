using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class FlamePostFX : MonoBehaviour
{
    public Volume volume;
    public FlameSystem flame;
    public Beacon beacon;

    [Header("Vignette")]
    public float vignetteAtNoFlame = 0.45f;     // energy = 0 (edges closed in)
    public float vignetteAtFullFlame = 0.25f;   // energy = 100 (open, brighter)
    public float vignetteWhenBeaconLit = 0.2f;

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
            vignette.intensity.value = vignetteWhenBeaconLit;
            return;
        }

        if (flame == null) return;
        vignette.intensity.value = Mathf.Lerp(vignetteAtNoFlame, vignetteAtFullFlame, flame.Energy / 100f);
    }
}