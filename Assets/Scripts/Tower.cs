using UnityEngine;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    public enum TowerType { Bomb, Sniper, Pin }
    public TowerType type;

    [Header("Configuration")]
    public Transform firePoint;
    public float range = 5f;
    public float damage = 10f;
    public float cooldown = 1f;

    public GameObject projectilePrefab;
    
    // Leveling
    public int level = 1;
    private int[] upgradeCosts;

    public float explosionRadius = 2f;

    private float fireTimer = 0f;
    private Enemy target;

    void Start()
    {
        // Set initial Costs based on type
        if(type == TowerType.Bomb) upgradeCosts = new int[] { 100, 300, 800 }; 
        else if(type == TowerType.Sniper) upgradeCosts = new int[] { 150, 400, 1000 };
        else if(type == TowerType.Pin) upgradeCosts = new int[] { 50, 150, 400 }; // Example costs
        // Define other costs if needed, defaulting to Bomb structure for example
        else upgradeCosts = new int[] { 100, 300, 800 }; 
    }

    void Update()
    {
        FindTarget();
        
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f && target != null)
        {
            Shoot();
            fireTimer = cooldown;
        }
    }

    void FindTarget()
    {
        // Simple distance check (No Physics OverlapSphere)
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        float shortestDist = Mathf.Infinity;
        Enemy nearest = null;

        foreach (Enemy e in enemies)
        {
            float d = Vector3.Distance(transform.position, e.transform.position);
            if (d < range && d < shortestDist)
            {
                shortestDist = d;
                nearest = e;
            }
        }
        target = nearest;
    }

    void Shoot()
{
    if (projectilePrefab == null || firePoint == null || target == null) return;

    GameObject projGo = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
    BaseProjectile proj = projGo.GetComponent<BaseProjectile>();
    
    if (proj != null)
    {
        // 1. Handle Bomb-specific stats
        if (type == TowerType.Bomb && proj is BombProjectile)
        {
            ((BombProjectile)proj).explosionRadius = this.explosionRadius;
        }

        // 2. Setup the common movement stats
        float bulletSpeed = (type == TowerType.Sniper) ? 40f : 15f;
        proj.Setup(target.transform, damage, bulletSpeed);
    }
}

    public void Upgrade()
    {
        if (level >= 3) return;
        
        // Check Gold
        int cost = upgradeCosts[level - 1]; // level 1 is index 0
        if(GameManager.Instance.gold < cost) return;

        GameManager.Instance.SpendGold(cost);
        level++;

        // Apply Stats
        if (type == TowerType.Bomb)
        {
            range += 2f; // Increase radius/range
            damage += 20f; // Increase damage
            explosionRadius += 1f; // Increase explosion radius
        }
        else if (type == TowerType.Sniper)
        {
            if (level == 2) cooldown -= 0.5f;
            if (level == 3) damage += 50f;
        }
        else if (type == TowerType.Pin)
        {
            damage += 5f;
        }
    }

    void OnMouseDown()
    {
        // Huwag bubuksan ang UI kung may naclick na ibang UI element
        if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;
        
        UpgradeUI.Instance.Open(this);
    }
}