using System;
using UnityEngine;

[RequireComponent(typeof(FlameSystem))]
public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float drainPerSecond = 10f;

    public float Health { get; private set; }
    public bool InDanger { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<float> OnHealthChanged;
    public event Action OnDied;
    public static event Action<PlayerHealth> OnRepel;   // Sayed's Wanderer listens to this

    FlameSystem flame;
    float lastContactTime = -999f;

    public GameBalanceConfig balance;
    void Awake() { flame = GetComponent<FlameSystem>(); Health = maxHealth; if (balance != null) drainPerSecond = balance.healthDrainPerSecond;}
    void Start() { OnHealthChanged?.Invoke(Health); }
    void OnEnable() { FuelPickup.OnAnyCollected += HandleFuel; }
    void OnDisable() { FuelPickup.OnAnyCollected -= HandleFuel; }

    // Called every physics frame by the Wanderer's ContactZone while it is chasing and touching
    public void RegisterContact() { lastContactTime = Time.time; }

    void Update()
    {
        if (IsDead) return;
        InDanger = flame.IsOut || (Time.time - lastContactTime) < 0.2f;
        if (!InDanger) return;

        Health = Mathf.Max(0f, Health - drainPerSecond * Time.deltaTime);
        OnHealthChanged?.Invoke(Health);
        if (Health <= 0f) { IsDead = true; OnDied?.Invoke(); }
    }

    void HandleFuel(GameObject who)
    {
        // FuelPickup adds energy BEFORE this event, so flame.IsOut is already false here
        if (who != gameObject || !InDanger) return;
        lastContactTime = -999f;
        InDanger = false;
        OnRepel?.Invoke(this);
    }

    public void ResetHealth()
    {
        IsDead = false;
        Health = maxHealth;
        lastContactTime = -999f;
        OnHealthChanged?.Invoke(Health);
    }
}
