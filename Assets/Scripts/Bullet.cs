using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxLifeTime;
    [SerializeField] private string targetTag;
    [SerializeField] private ParticleSystem bulletHitVFX;

    private Rigidbody bulletRigidbody;

    private float damage;
    private LayerMask targetLayerMask;

    private void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Destroy(gameObject, maxLifeTime);
    }

    public void InitFromSO(float damageSO, LayerMask layerMaskSO, Vector3 flyDirection)
    {
        damage = damageSO;
        targetLayerMask = layerMaskSO;

        transform.forward = flyDirection;

        if(bulletRigidbody != null)
        {
            bulletRigidbody.velocity = flyDirection * speed;
        }

        Invoke(nameof(SelfDestroy), maxLifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Weapon")) return;

        if (other.CompareTag(targetTag))
        {
            if (other.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(damage);
                Instantiate(bulletHitVFX, transform.position, Quaternion.identity);
            }

            SelfDestroy();
        }
       
        else if (!other.isTrigger) // Triggered obj which is not target 
        {
            SelfDestroy();
        }
    }

    private void SelfDestroy()
    {
        CancelInvoke(nameof(SelfDestroy));

        Destroy(gameObject);
    }
}
