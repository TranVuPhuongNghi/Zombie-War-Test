using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageable 
{
    float CurrentHealth { get; }
    float MaxHealth { get; }

    void TakeDamage(float damage);
}
