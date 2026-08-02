using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponVisual : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private ParticleSystem fireVFX;

    public Transform FirePoint => firePoint;
    
    public void PlayerVFX()
    {
        if (fireVFX != null)
        {
            Instantiate(fireVFX, FirePoint.position, FirePoint.rotation);
        }
    }
}
