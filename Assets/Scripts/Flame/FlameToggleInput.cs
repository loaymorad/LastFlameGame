using UnityEngine;

[RequireComponent(typeof(FlameSystem))]
public class FlameToggleInput : MonoBehaviour
{
    FlameSystem flame;
    void Awake() { flame = GetComponent<FlameSystem>(); }

    void Update()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll < 0f) flame.SetDimmed(true);    // scroll down = small flame
        else if (scroll > 0f) flame.SetDimmed(false);
    }
}
