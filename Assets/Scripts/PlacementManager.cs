using UnityEngine;
using System.Collections.Generic; // Required for List
public class PlacementManager : MonoBehaviour
{
    public BezierPath enemyPath; // Reference to your path script
    public float pathAvoidanceRadius = 1.5f;
    public float towerBufferRadius = 2.0f; // Minimum distance between towers

    // Keep track of all towers currently in the scene
    private List<Vector3> placedTowerPositions = new List<Vector3>();

    void Update()
    {
        if (GameManager.Instance.activeTowerToBuild != null)
        {
            HandlePlacement();
        }
    }

    void HandlePlacement()
    {
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 worldPoint = ray.GetPoint(enter);

            // Check if point is clear of path AND other towers
            if (IsPointClearOfPath(worldPoint) && IsPointClearOfTowers(worldPoint))
            {
                if (Input.GetMouseButtonDown(0))
                {
                    PlaceTower(worldPoint);
                }
            }
        }
    }

    bool IsPointClearOfTowers(Vector3 point)
    {
        foreach (Vector3 towerPos in placedTowerPositions)
        {
            // Calculate distance on the XZ plane
            float distance = Vector3.Distance(new Vector3(point.x, 0, point.z), new Vector3(towerPos.x, 0, towerPos.z));
            
            if (distance < towerBufferRadius)
            {
                return false; // Too close to another tower!
            }
        }
        return true;
    }

    bool IsPointClearOfPath(Vector3 point)
    {
        // We sample the Bezier curve at intervals to see if the click is too close
        // Increase 20 to 50 for more precision
        for (float t = 0; t <= 1; t += 0.05f) 
        {
            Vector3 pathPoint = enemyPath.GetPoint(t);
            // We only care about X and Z distance (horizontal)
            pathPoint.y = 0;
            Vector3 checkPoint = point;
            checkPoint.y = 0;

            if (Vector3.Distance(checkPoint, pathPoint) < pathAvoidanceRadius)
            {
                return false; // Too close to the path!
            }
        }
        return true;
    }

    void PlaceTower(Vector3 position)
    {
        int cost = GameManager.Instance.activeBuildCost;
        if (GameManager.Instance.gold >= cost)
        {
            GameManager.Instance.SpendGold(cost);
            Instantiate(GameManager.Instance.activeTowerToBuild, position, Quaternion.identity);
            
            // Record this position so future towers avoid it
            placedTowerPositions.Add(position);
            
            GameManager.Instance.activeTowerToBuild = null;
        }
    }
}