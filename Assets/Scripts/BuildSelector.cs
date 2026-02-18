using UnityEngine;

public class BuildSelector : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public GameObject bombPrefab;
    public GameObject sniperPrefab;
    public GameObject pinPrefab;

    // These functions will be linked to your UI Buttons
    public void SelectBomb() { SetActive(bombPrefab, 100); }
    public void SelectSniper() { SetActive(sniperPrefab, 200); } // Set costs as needed
    public void SelectPin() { SetActive(pinPrefab, 50); }

    private void SetActive(GameObject prefab, int cost)
    {
        GameManager.Instance.activeTowerToBuild = prefab;
        GameManager.Instance.activeBuildCost = cost;
        Debug.Log("Selected: " + prefab.name);
    }
}