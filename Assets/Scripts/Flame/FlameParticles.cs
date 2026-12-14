using UnityEngine;

public class FlameParticles : MonoBehaviour
{
    public FlameSystem flame;
    public float minScale = 0.35f, maxScale = 1.2f;

    void Awake() { if (flame == null) flame = GetComponentInParent<FlameSystem>(); }

    void Update()
    {
        float s = Mathf.Lerp(minScale, maxScale, flame.Energy / 100f);
        transform.localScale = Vector3.one * s;
    }
}