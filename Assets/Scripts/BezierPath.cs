using UnityEngine;

public class BezierPath : MonoBehaviour
{
    public Transform p0, p1, p2, p3; // Assign these 4 points in Inspector

    // The math formula for Cubic Bezier
    public Vector3 GetPoint(float t)
    {
        t = Mathf.Clamp01(t);
        float oneMinusT = 1f - t;
        
        return
            oneMinusT * oneMinusT * oneMinusT * p0.position +
            3f * oneMinusT * oneMinusT * t * p1.position +
            3f * oneMinusT * t * t * p2.position +
            t * t * t * p3.position;
    }

    private void OnDrawGizmos()
    {
        if (p0 == null || p3 == null) return;
        Gizmos.color = Color.green;
        Vector3 prev = p0.position;
        for (float t = 0; t <= 1; t += 0.05f)
        {
            Vector3 curr = GetPoint(t);
            Gizmos.DrawLine(prev, curr);
            prev = curr;
        }
    }
}
