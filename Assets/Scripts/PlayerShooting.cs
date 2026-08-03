using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private PlayerAnimation playerAnimation;    
    [SerializeField] private LayerMask targetLayerMask;
    [SerializeField] private ThirdPersonShooterController shooterController;

    private IWeaponStrategy currentWeaponStrategy;
    private WeaponVisual currentWeaponVisual;

    private float nextTimeToFire = 0f;
    private bool isAiming;

    public bool IsAiming => isAiming;

    private Vector3 savedAimTargetPoint;
    // Start is called before the first frame update
    void Start()
    {
        if(playerAnimation == null) playerAnimation = GetComponent<PlayerAnimation>();
        if(weaponManager == null) weaponManager = GetComponent<WeaponManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerAnimation != null && playerAnimation.IsBaseHurting) return;

        HandleAutoDrawGunWhenShootWithoutDrawFirst();

        if (currentWeaponStrategy == null || !weaponManager.IsGunInHand) return;

        HandleAiming();
        HandleShooting();
        HandleLoweringGun();
    }

    public void SetWeaponStrategy(IWeaponStrategy strategy, WeaponVisual visual)
    {
        currentWeaponStrategy = strategy;
        currentWeaponVisual = visual;
    }

    public void ClearWeapon()
    {
        currentWeaponStrategy = null;
        currentWeaponVisual = null;
        if (isAiming)
        {
            isAiming = false;
            playerAnimation.SetAimingStateAnimation(false);
        }
    }

    private void HandleAutoDrawGunWhenShootWithoutDrawFirst()
    {
        bool hasInput = Input.GetMouseButtonDown(0) || Input.GetMouseButton(1);

        if (hasInput && !weaponManager.IsGunInHand)
        {
            weaponManager.AutoDrawGun();
        }
    }

    private void HandleAiming()
    {
        bool isHoldingRightClick = Input.GetMouseButton(1);

        bool aimInput = isHoldingRightClick || Input.GetMouseButton(0);

        if(aimInput != isAiming)
        {
            isAiming = aimInput;
            playerAnimation.SetAimingStateAnimation(isAiming); // Aim 
        }
    }

    private void HandleShooting()
    {
        bool isShootingInput = Input.GetMouseButtonDown(0);

        if(isShootingInput && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + currentWeaponStrategy.WeaponDataSO.cooldown;
            // If haven't aim but want to shoot, change to aim before shoot 
            if (!isAiming)
            {
                isAiming = true;
                playerAnimation.SetAimingStateAnimation(true);
            }

            savedAimTargetPoint = shooterController != null ?
                shooterController.GetMouseToScreenPoint() :
                transform.position + transform.forward * 100f;

            playerAnimation.TriggerShootingAnimation(); // SHOOT ANIMATION 

            // IF IS THROWABLE => BOOM 
            if (currentWeaponStrategy.WeaponDataSO.isThrowable)
            {
                // TRIGGER THROW ANIMATION by EVENT 
            }
            else
            {
                AudioManager.Instance.PlaySFX(SoundType.Weapon_Shoot, transform.position); // AUDIO

                currentWeaponStrategy.ExecuteShoot
                    (targetLayerMask, currentWeaponVisual, savedAimTargetPoint); // Take Damage 
            }
        }
    }

    public void ExecuteDelayedThrow()
    {
        if (currentWeaponStrategy != null)
        {
            currentWeaponStrategy.ExecuteShoot(targetLayerMask, currentWeaponVisual, savedAimTargetPoint);
        }
    }

    private void HandleLoweringGun()
    {
        if(!Input.GetMouseButton(0) && !Input.GetMouseButton(1) && isAiming)
        {
            isAiming = false;
            playerAnimation.SetAimingStateAnimation(false); // Holding 
        }
    } 
}
