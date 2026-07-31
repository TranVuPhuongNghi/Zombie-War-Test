using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotgunWeapon : IWeaponStrategy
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

        for(int i = 0; i < WeaponData.bulletCountPerShoot; i++)
        {
            Vector3 shootDirection = firePoint.forward;

            shootDirection.x += Random.Range(-WeaponData.spreadAngle, WeaponData.spreadAngle) * 0.01f;
            shootDirection.y += Random.Range(-WeaponData.spreadAngle, WeaponData.spreadAngle) * 0.01f;

            Ray ray = new Ray(firePoint.position, shootDirection.normalized);
            if(Physics.Raycast(ray, out RaycastHit hit, WeaponData.range, targetMask))
            {
                if(hit.collider.TryGetComponent<IDamageable>(out IDamageable damageable))
                {
                    damageable.TakeDamage(WeaponData.damagePerBullet);
                }
            }
             
        }
    }
    
}
