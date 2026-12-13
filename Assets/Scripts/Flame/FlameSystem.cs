using UnityEngine;

public class FlameSystem : MonoBehaviour
{
    [SerializeField] float energy = 100f;
    [SerializeField] float baseDecay = 2f;            // units per second
    [SerializeField] float sprintDecayMultiplier = 2f;

    public bool IsSprinting { get; set; }
    public bool IsDimmed { get; set; }                // manual toggle

    public float Energy => energy;
    public float Radius => 0.08f * (IsDimmed ? Mathf.Min(energy, 50f) : energy);
    public bool IsLarge => !IsDimmed && energy > 50f;
    public bool IsOut => energy <= 0f;

    public event System.Action<float> OnEnergyChanged;
    public event System.Action<bool> OnSizeChanged;   // true = large

    bool wasLarge = true;

    void Start() { OnEnergyChanged?.Invoke(energy); }

    void Update()
    {
        if (IsOut) return;
        float rate = baseDecay * (IsSprinting ? sprintDecayMultiplier : 1f);
        Add(-rate * Time.deltaTime);  // timeScale = 0 pauses this automatically
    }

    public void Add(float amount) { SetEnergy(energy + amount); }

    public void SetEnergy(float v)
    {
        energy = Mathf.Clamp(v, 0f, 100f);
        OnEnergyChanged?.Invoke(energy);
        if (IsLarge != wasLarge) { wasLarge = IsLarge; OnSizeChanged?.Invoke(wasLarge); }
    }

    public void SetDimmed(bool dimmed)
    {
        IsDimmed = dimmed;
        if (IsLarge != wasLarge) { wasLarge = IsLarge; OnSizeChanged?.Invoke(wasLarge); }
    }
    
    public GameBalanceConfig balance;
void Awake()
{
    if (balance != null) { baseDecay = balance.baseDecay; sprintDecayMultiplier = balance.sprintDecayMultiplier; }
}
}
