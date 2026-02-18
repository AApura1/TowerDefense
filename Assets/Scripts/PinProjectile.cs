using UnityEngine;
using System.Collections;

// Ensure the file is named PinProjectile.cs exactly
public class PinProjectile : BaseProjectile
{
    protected override IEnumerator MoveRoutine()
    {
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
        Destroy(gameObject);
    }
}