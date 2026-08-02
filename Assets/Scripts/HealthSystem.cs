using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth;
    [SerializeField] private CharacterAnimation characterAnimation;
    [SerializeField] private float delayAfterDeath = 2f;
    
    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;

    public bool IsDead { get; private set; } = false;

    public event Action<float, float> OnHealthChange;
    public event Action OnDeath;

    void Start()
    {
        CurrentHealth = MaxHealth;

        OnHealthChange?.Invoke(CurrentHealth, MaxHealth); 

        if (characterAnimation == null)
        {
            characterAnimation = GetComponent<CharacterAnimation>();
        }
    }

    private void OnEnable()
    {
        IsDead = false;
        CurrentHealth = MaxHealth;

        if (TryGetComponent<Collider>(out var col))
        {
            col.enabled = true; 
        }

        OnHealthChange?.Invoke(CurrentHealth, MaxHealth);
    }

    public void TakeDamage(float damage)
    {
        if(IsDead) return;

        CurrentHealth -= damage;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);

        OnHealthChange?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"{this.gameObject.name} took {damage} damage! CurrentHealth = {CurrentHealth}");

        if (CurrentHealth <= 0)
        {
            Die();
        }
        else
        {
            Hurt();
        }
    }

    private void Hurt()
    {
        if (characterAnimation == null) return;

        characterAnimation.TriggerTakeDamageAnimation();
    }

    private void Die()
    {
        IsDead = true;

        if (characterAnimation == null) return;

        characterAnimation.TriggerDieAnimation();

        if(TryGetComponent<Collider>(out var col))
        {
            col.enabled = false;
        }

        OnDeath?.Invoke();

        Invoke(nameof(ReturnToPool), delayAfterDeath);
    }

    private void ReturnToPool()
    {
        ObjectPoolManager.Instance.PutBackToPool(gameObject);
    }
}
