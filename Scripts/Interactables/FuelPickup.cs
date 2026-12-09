using UnityEngine;

public class FuelPickup : MonoBehaviour
{
    public float amount = 25f;
    public AudioClip pickupClip;
    public float bobHeight = 0.15f, bobSpeed = 2f;

    public static event System.Action<GameObject> OnAnyCollected;

    bool consumed;
    Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter(Collider other)
    {
        if (consumed || !other.CompareTag("Player")) return;
        var flame = other.GetComponent<FlameSystem>();
        if (flame == null) return;

        consumed = true;
        flame.Add(amount);
        if (AudioManager.I != null) AudioManager.I.PlaySFX(pickupClip);
        OnAnyCollected?.Invoke(other.gameObject);   // Loay's PlayerHealth listens to this
        gameObject.SetActive(false);
    }
}
