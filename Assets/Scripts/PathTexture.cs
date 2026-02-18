using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PathTexture : MonoBehaviour
{
    public BezierPath path;
    public int resolution = 50; // How smooth the road is
    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        DrawPath();
    }

    void DrawPath()
    {
        line.positionCount = resolution;
        
        for (int i = 0; i < resolution; i++)
        {
            float t = i / (float)(resolution - 1);
            // Get the point from your existing Bezier math
            Vector3 point = path.GetPoint(t);
            
            // Raise it slightly (0.01) so it doesn't "flicker" with the ground
            line.SetPosition(i, new Vector3(point.x, 0.01f, point.z));
        }
    }
}