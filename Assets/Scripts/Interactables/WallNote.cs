using TMPro;
using UnityEngine;

public class WallNote : MonoBehaviour
{
    public TMP_Text text;
    public float readDistance = 4.5f;
    public float fadeSpeed = 3f;

    FlameSystem flame;
    Transform player;

    public bool IsReadable { get; private set; }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) { player = p.transform; flame = p.GetComponent<FlameSystem>(); }
        if (text == null) text = GetComponent<TMP_Text>();
        text.alpha = 0f;
    }

    void Update()
    {
        if (flame == null) return;
        float dist = Vector3.Distance(player.position, transform.position);
        // Less is more: only readable when the flame is SMALL (1-50) and close
        IsReadable = !flame.IsLarge && !flame.IsOut && dist <= readDistance;
        float target = IsReadable ? 1f : 0f;
        text.alpha = Mathf.MoveTowards(text.alpha, target, fadeSpeed * Time.deltaTime);
    }
}