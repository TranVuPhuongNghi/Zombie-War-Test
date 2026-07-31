using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeaponStrategy
{
    WeaponDataSO WeaponData { get; }

    void Init(WeaponDataSO weaponData);

    void ExecuteShoot(LayerMask targetMask, WeaponVisual weaponVisual);
}
