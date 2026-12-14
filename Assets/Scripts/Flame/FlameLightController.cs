using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlameLightController : MonoBehaviour
{
    public FlameSystem flame;
    public float rangeScale = 1f;      // raise to 1.4 if the edge looks too dark
    public float minRange = 0.8f;
    public float baseIntensity = 3f;
    public float flickerAmount = 0.25f;
    public float flickerSpeed = 7f;
    public float smoothing = 8f;

    Light l;
    float seed;

    void Awake()
    {
        l = GetComponent<Light>();
        seed = Random.value * 100f;
        if (flame == null) flame = GetComponentInParent<FlameSystem>();
    }

    void Update()
    {
        float target = Mathf.Max(minRange, flame.Radius * rangeScale);
        l.range = Mathf.Lerp(l.range, target, smoothing * Time.deltaTime);

        float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        float flicker = 1f + (n - 0.5f) * 2f * flickerAmount;
        l.intensity = baseIntensity * flicker * (flame.IsOut ? 0.2f : 1f);
    }
}