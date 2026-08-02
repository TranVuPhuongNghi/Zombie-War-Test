using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoomWeapon : IWeaponStrategy
{
    public WeaponDataSO WeaponDataSO { get; private set; }

    public void Init(WeaponDataSO _weaponData)
    {
        WeaponDataSO = _weaponData;
    }

    public void ExecuteShoot(LayerMask targetMask, WeaponVisual weaponVisual, Vector3 aimTargetPoint)
    {
        if (WeaponDataSO.bulletPrefab == null) return;

        Vector3 spawnPosition = Vector3.zero;

        if (weaponVisual != null)
        {
            spawnPosition = (weaponVisual.FirePoint != null)
                ? weaponVisual.FirePoint.position
                : weaponVisual.transform.position;
        }

        Vector3 throwDirection = (aimTargetPoint - spawnPosition).normalized;
        if (throwDirection == Vector3.zero) throwDirection = weaponVisual.transform.forward;

        Quaternion throwRotation = Quaternion.LookRotation(throwDirection);

        GameObject bombObj = ObjectPoolManager.Instance.GetFromPool
            (WeaponDataSO.bulletPrefab, spawnPosition, throwRotation);

        if (bombObj.TryGetComponent<BoomProjectile>(out BoomProjectile grenade))
        {
            grenade.InitProjectile(
                WeaponDataSO.damagePerBullet,
                WeaponDataSO.explosionRadius,
                WeaponDataSO.arcHeight,
                targetMask,
                aimTargetPoint
            );
        }
    }
}
