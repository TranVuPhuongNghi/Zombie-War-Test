using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolWeapon : IWeaponStrategy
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
        // SHOOT TOWARD AIM CROSSHAIR, NOT FIREPOINT FORWARD
        Vector3 shootDirection = (aimTargetPoint - firePoint.position).normalized;

        if(shootDirection == Vector3.zero)
        {
            shootDirection = firePoint.forward;
        }
        // Bullet Rotate toward Shoot Direction
        // (Shoot Direction = Direction from Firepoint to Crosshair)
        Quaternion bulletRotation = Quaternion.LookRotation(shootDirection);

        GameObject bulletObj = ObjectPoolManager.Instance.GetFromPool
            (WeaponDataSO.bulletPrefab, firePoint.position, bulletRotation);

        if (bulletObj.TryGetComponent<Bullet>(out Bullet bullet))
        {
            bullet.InitFromSO(WeaponDataSO.damagePerBullet, targetMask, shootDirection);
        }
    }
}
