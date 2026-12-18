using UnityEngine;

public class LevelStartSettings : MonoBehaviour
{
    public float startEnergy = 60f;

    void Start()
    {
        var flame = FindFirstObjectByType<FlameSystem>();
        if (flame != null) flame.SetEnergy(startEnergy);
    }
}