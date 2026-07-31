using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolWeapon : IWeaponStrategy
{
    public WeaponDataSO WeaponData { get; private set; }

    public void Init(WeaponDataSO _weaponData) // Inject DataSO since not MonoBehavior 
    {
        WeaponData = _weaponData;
    }

    public void ExecuteShoot(LayerMask targetMask, WeaponVisual weaponVisual)
    {
        if (weaponVisual == null) return;
        weaponVisual.PlayerVFX();

        Transform firePoint = weaponVisual.FirePoint;
        if (firePoint == null) return;

        Ray ray = new Ray(firePoint.position, firePoint.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, WeaponData.range, targetMask))
        {
            if(hit.collider.TryGetComponent<IDamageable>(out IDamageable damageable))
            {
                damageable.TakeDamage(WeaponData.damagePerBullet);                
            }
        }
    }
}
