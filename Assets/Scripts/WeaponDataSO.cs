using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct WeaponTransformData
{
    public Vector3 localPosition;
    public Vector3 localRotation;
}

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapon/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    public string weaponName;
    public float cooldown;
    public int weaponID;
    public float weaponScale;
    public AnimatorOverrideController overrideController;

    public GameObject weaponPrefab;
    public WeaponTransformData backTransformData;
    public WeaponTransformData handTransformData;

    public GameObject bulletPrefab;
    public float range;
    public float damagePerBullet;
    public int bulletCountPerShoot;
    public float spreadAngle;

    public bool isThrowable;
    public float explosionRadius;
    public float arcHeight = 3f;
}   
