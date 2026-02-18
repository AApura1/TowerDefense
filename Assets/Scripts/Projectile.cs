using UnityEngine;
using System.Collections;

public class Projectile : MonoBehaviour
{
    private Transform target;
    private float damage;
    private float speed = 15f;
    private bool isBomb = false;
    private float explosionRadius = 0f;

    public void Initialize(Transform targetEnemy, float dmg, bool bomb = false, float radius = 0f)
    {
        target = targetEnemy;
        damage = dmg;
        isBomb = bomb;
        explosionRadius = radius;
        StartCoroutine(FlyTowardsTarget());
    }

    IEnumerator FlyTowardsTarget()
    {
        // Capture the last known position in case the enemy dies while projectile is in air
        Vector3 lastKnownPos = target.position;

        while (target != null && Vector3.Distance(transform.position, target.position) > 0.2f)
        {
            lastKnownPos = target.position;
            
            // Move without Physics
            transform.position = Vector3.MoveTowards(transform.position, lastKnownPos, speed * Time.deltaTime);
            
            // Optional: Rotate to face the target
            transform.LookAt(lastKnownPos);
            
            yield return null;
        }

        // Impact reached
        OnImpact(lastKnownPos);
    }

    void OnImpact(Vector3 impactPoint)
    {
        if (isBomb)
        {
            // Requirement: Bomb kills enemies around the radius
            Explode(impactPoint);
        }
        else if (target != null)
        {
            // Single target damage (Sniper/Pin)
            target.GetComponent<Enemy>().TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    void Explode(Vector3 point)
    {
        // Juice: You could spawn a simple particle effect here
        
        // Mathematical AOE (No Physics.OverlapSphere)
        Enemy[] allEnemies = FindObjectsOfType<Enemy>();
        foreach (Enemy e in allEnemies)
        {
            if (Vector3.Distance(point, e.transform.position) <= explosionRadius)
            {
                e.TakeDamage(damage);
            }
        }
    }
}