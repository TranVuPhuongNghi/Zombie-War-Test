using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeaponStrategy
{
    WeaponDataSO WeaponDataSO { get; }

    void Init(WeaponDataSO weaponData);

    void ExecuteShoot(LayerMask targetMask, WeaponVisual weaponVisual, Vector3 aimTargetPoint);
}
