using UnityEngine;

public class FlamePostFX : MonoBehaviour
{
    public FlameSystem flame;
    void Start() { if (flame == null) flame = FindFirstObjectByType<FlameSystem>(); }
}