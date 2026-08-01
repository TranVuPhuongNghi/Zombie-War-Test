using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damage;
    [SerializeField] private float attackCooldown;
    [SerializeField] private float attackHitRadius;

    [SerializeField] private EnemyAnimation enemyAnimation;
    [SerializeField] private HealthSystem healthSystem;

    private float nextAttackTime = 0;
    private Transform targetTransform;
    // Start is called before the first frame update
    void Start()
    {
        if (enemyAnimation == null) enemyAnimation = GetComponent<EnemyAnimation>();
        if (healthSystem == null) healthSystem = GetComponent<HealthSystem>();
    }

    public void TryAttack(Transform playerTransform)
    {
        if (healthSystem == null || healthSystem.IsDead) return;

        targetTransform = playerTransform;

        if(Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            ExecuteAttack();
        }
    }

    private void ExecuteAttack()
    {
        if (enemyAnimation == null) return;

        enemyAnimation.TriggerAttackAnimation();
    }

    public void OnAttackHit()
    {
        ApplyDamageToTarget();
    }

    private void ApplyDamageToTarget()
    {
        if (targetTransform == null) return;

        float sqrDistanceToTarget = (targetTransform.position - transform.position).sqrMagnitude;

        if(sqrDistanceToTarget <= attackHitRadius * attackHitRadius)
        {
            if(targetTransform.TryGetComponent<IDamageable>(out IDamageable target))
            {
                target.TakeDamage(damage);
            }
        }
    }
}
