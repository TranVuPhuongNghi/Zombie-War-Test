using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth;
    [SerializeField] private CharacterAnimation characterAnimation;
    
    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;

    private bool isDead = false;

    public event Action<float, float> OnHealthChange;

    public void TakeDamage(float damage)
    {
        if(isDead) return;

        CurrentHealth -= damage;
        CurrentHealth = Math.Clamp(CurrentHealth, 0f, MaxHealth);

        OnHealthChange?.Invoke(CurrentHealth, MaxHealth);

        Debug.Log($"{this.gameObject.name} took {damage} damage! CurrentHealth = {CurrentHealth}");

        Hurt();

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void Hurt()
    {
        characterAnimation.TriggerTakeDamageAnimation();
    }

    private void Die()
    {
        isDead = true;
        characterAnimation.TriggerDieAnimation();

        if(TryGetComponent<Collider>(out var col))
        {
            col.enabled = false;
        }

        if(TryGetComponent<EnemyAnimation>(out EnemyAnimation enemy))
        {
            Destroy(enemy);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        CurrentHealth = MaxHealth;
        if (characterAnimation == null)
        {
            characterAnimation = GetComponent<CharacterAnimation>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
