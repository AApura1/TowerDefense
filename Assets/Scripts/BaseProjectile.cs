using UnityEngine;
using System.Collections;

public abstract class BaseProjectile : MonoBehaviour
{
    protected Transform target;
    protected float damage;
    protected float speed;

    public void Setup(Transform targetEnemy, float dmg, float projSpeed)
    {
        target = targetEnemy;
        damage = dmg;
        speed = projSpeed;
        StartCoroutine(MoveRoutine());
    }

    protected abstract IEnumerator MoveRoutine();
    protected abstract void OnImpact();
}