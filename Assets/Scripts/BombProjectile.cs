using UnityEngine;
using System.Collections;
public class BombProjectile : BaseProjectile
{
    public float explosionRadius;

        protected override IEnumerator MoveRoutine()
    {
        Vector3 startPos = transform.position;
        // Safety: Ensure target exists at start
        if (target == null) { OnImpact(); yield break; }
        
        Vector3 targetPos = target.position; 
        float duration = 1.0f; 
        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Mathematical Lerp (No Physics)
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, t);
            
            // Add Arcing Juice
            currentPos.y += Mathf.Sin(t * Mathf.PI) * 3.0f;

            transform.position = currentPos;

            // CRITICAL: Prevent hang
            yield return null; 
        }
        OnImpact();
    }

    protected override void OnImpact()
{
    Enemy[] enemies = FindObjectsOfType<Enemy>();
    foreach (Enemy e in enemies)
    {
        // Add a null check to prevent the crash
        if (e != null)
        {
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist <= explosionRadius)
            {
                e.TakeDamage(damage);
            }
        }
    }
    
    // Create visual effect
    GameObject explosion = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    explosion.transform.position = transform.position;
    Destroy(explosion.GetComponent<Collider>());
    Destroy(explosion, 0.2f);
    
    // THIS LINE MUST RUN
    Debug.Log("Bomb Destroyed!"); 
    Destroy(gameObject);
}
}