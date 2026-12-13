using UnityEngine;

public class WaypointPath : MonoBehaviour
{
    public Transform[] points;

    public int Count => points == null ? 0 : points.Length;
    public Transform Get(int i) => points[((i % Count) + Count) % Count];

    void OnDrawGizmos()
    {
        if (points == null || points.Length == 0) return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null) continue;
            Gizmos.DrawSphere(points[i].position, 0.25f);
            Transform next = points[(i + 1) % points.Length];
            if (next != null) Gizmos.DrawLine(points[i].position, next.position);
        }
    }
}
