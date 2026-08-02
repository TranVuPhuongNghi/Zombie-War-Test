using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotgunWeapon : IWeaponStrategy
{
    public WeaponDataSO WeaponDataSO { get; private set; }

    public void Init(WeaponDataSO _weaponData) // Inject DataSO since not MonoBehavior 
    {
        WeaponDataSO = _weaponData;
    }

    public void ExecuteShoot(LayerMask targetMask, WeaponVisual weaponVisual, Vector3 aimTargetPoint)
    {
        if (weaponVisual == null) return;

        weaponVisual.PlayerVFX();

        Transform firePoint = weaponVisual.FirePoint;
        if (firePoint == null || WeaponDataSO.bulletPrefab == null) return;

        Vector3 baseShootDirection = (aimTargetPoint - firePoint.position).normalized;
        if (baseShootDirection == Vector3.zero)
        {
            baseShootDirection = firePoint.forward;
        }

        Quaternion baseRotation = Quaternion.LookRotation(baseShootDirection);

        for (int i = 0; i < WeaponDataSO.bulletCountPerShoot; i++)
        {
            float randomSpreadX = Random.Range(-WeaponDataSO.spreadAngle, WeaponDataSO.spreadAngle);
            float randomSpreadY = Random.Range(-WeaponDataSO.spreadAngle, WeaponDataSO.spreadAngle);

            Quaternion bulletRotation = baseRotation * Quaternion.Euler(randomSpreadX, randomSpreadY, 0f);
            Vector3 finalBulletDirection = bulletRotation * Vector3.forward;

            GameObject bulletObj = ObjectPoolManager.Instance.GetFromPool
                (WeaponDataSO.bulletPrefab, firePoint.position, bulletRotation);

            if (bulletObj.TryGetComponent<Bullet>(out Bullet bullet))
            {
                bullet.InitFromSO(WeaponDataSO.damagePerBullet, targetMask, finalBulletDirection);
            }
        }
    }
}
