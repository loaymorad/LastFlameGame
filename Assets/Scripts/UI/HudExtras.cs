using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudExtras : MonoBehaviour
{
    public Image healthFill;       // the thin red bar
    public TMP_Text keysText;      // "KEYS 0"
    public TMP_Text promptText;    // "E   Take the key"

    PlayerHealth health;
    // TODO: uncomment when Menna pushes PlayerInventory
    // PlayerInventory inventory;

    void Start()
    {
        health = FindFirstObjectByType<PlayerHealth>();

        if (health != null)
        {
            health.OnHealthChanged += SetHealth;
            SetHealth(health.Health);
        }

        // TODO: uncomment when Menna pushes PlayerInventory
        // inventory = FindFirstObjectByType<PlayerInventory>();
        // if (inventory != null)
        // {
        //     inventory.OnKeysChanged += SetKeys;
        //     SetKeys(inventory.Keys);
        // }

        PlayerInteractor.OnPromptChanged += SetPrompt;
        SetPrompt("");
    }

    void OnDestroy()
    {
        if (health != null)
            health.OnHealthChanged -= SetHealth;

        // TODO: uncomment when Menna pushes PlayerInventory
        // if (inventory != null)
        //     inventory.OnKeysChanged -= SetKeys;

        PlayerInteractor.OnPromptChanged -= SetPrompt;
    }

    void SetHealth(float h)
    {
        healthFill.fillAmount = h / health.maxHealth;
    }

    void SetKeys(int count)
    {
        keysText.text = "KEYS " + count;
    }

    void SetPrompt(string text)
    {
        promptText.text = text;
    }
}