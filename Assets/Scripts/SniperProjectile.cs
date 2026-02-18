using UnityEngine;
using System.Collections;
public class SniperProjectile : BaseProjectile
{
    protected override IEnumerator MoveRoutine()
    {
        // Sniper shots are nearly instantaneous
        Vector3 lastKnownPos = target != null ? target.position : transform.position;
        
        while (target != null && Vector3.Distance(transform.position, target.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            yield return null;
        }
        OnImpact();
    }

    protected override void OnImpact()
    {
        if (target != null) target.GetComponent<Enemy>().TakeDamage(damage);
        // Add a small camera shake on sniper impact for extra juice
        StartCoroutine(Juice.Shake(Camera.main.transform, 0.1f, 0.05f));
        Destroy(gameObject);
    }
}