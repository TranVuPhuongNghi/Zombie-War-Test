using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomProjectile : MonoBehaviour
{
    [SerializeField] private float flySpeed = 15f;
    [SerializeField] private float maxLifeTime = 5f;
    [SerializeField] private string targetTag = "Enemy";
    [SerializeField] private ParticleSystem explosionVFX;

    private float damage;
    private float explosionRadius;
    private float arcHeight;

    private Vector3 targetPoint;
    private Vector3 startPoint;

    private LayerMask targetLayerMask;

    private bool hasExploded = false;
    private Coroutine flyCoroutine;

    public void InitProjectile(float _damage, float _radius, float _arcHeight, LayerMask _layerMask, Vector3 _targetPoint)
    {
        hasExploded = false;
        CancelInvoke(nameof(SelfDestroyFallback));

        if (flyCoroutine != null)
        {
            StopCoroutine(flyCoroutine);
            flyCoroutine = null;
        }

        damage = _damage;
        explosionRadius = _radius;
        arcHeight = _arcHeight;
        targetLayerMask = _layerMask;
        targetPoint = _targetPoint;
        startPoint = transform.position;

        flyCoroutine = StartCoroutine(FlyInParabol());

        Invoke(nameof(SelfDestroyFallback), maxLifeTime);
    }

    private void SelfDestroyFallback()
    {
        Explode();
    }

    private IEnumerator FlyInParabol()
    {
        float distance = Vector3.Distance(startPoint, targetPoint);

        float duration = distance > 0.1f ? distance / flySpeed : 0.1f;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / duration; 

            Vector3 currentPos = Vector3.Lerp(startPoint, targetPoint, percent);

            currentPos.y += Mathf.Sin(percent * Mathf.PI) * arcHeight;

            transform.position = currentPos;

            transform.Rotate(Vector3.right * 360f * Time.deltaTime, Space.Self);

            yield return null;
        }

        transform.position = targetPoint;
        Explode();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Weapon")) return;

        if (other.CompareTag(targetTag) || !other.isTrigger)
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        CancelInvoke(nameof(SelfDestroyFallback));

        if (flyCoroutine != null)
        {
            StopCoroutine(flyCoroutine);
            flyCoroutine = null;
        }

        if (explosionVFX != null)
        {
            ObjectPoolManager.Instance.GetFromPool
                (explosionVFX.gameObject, transform.position, Quaternion.identity);
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, targetLayerMask);

        HashSet<IDamageable> damagedEntities = new HashSet<IDamageable>();

        foreach (Collider col in colliders)
        {
            if (col.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                if (!damagedEntities.Contains(damageable))
                {
                    damageable.TakeDamage(damage);
                    damagedEntities.Add(damageable);
                }
            }
        }

        ObjectPoolManager.Instance.PutBackToPool(gameObject);
    }
}
