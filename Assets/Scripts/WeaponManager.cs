using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum WeaponType { None, Pistol, Shotgun, Grenade }

public class WeaponManager : MonoBehaviour
{
    public enum WeaponAction { None, Draw, PutBack, Change }

    [System.Serializable]
    public struct WeaponConfig
    {
        public WeaponDataSO data;
        public enum StrategyType { SingleShot, MultiShot, Throwable }
        public StrategyType strategyType;
        public WeaponType weaponType;
    }

    [SerializeField] private WeaponConfig[] weaponConfigs;
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private PlayerAnimation playerAnimation;

    [SerializeField] private Transform backSocket;
    [SerializeField] private Transform handSocket;

    private List<IWeaponStrategy> availableWeaponStrategies = new List<IWeaponStrategy>();
    private List<GameObject> spawnedWeapons = new List<GameObject>();

    private int currentIndex = 0;
    private int nextIndex = 0;

    private bool isGunInHand = false;
    public bool IsGunInHand => isGunInHand;

    private WeaponAction currentAction = WeaponAction.None;

    public event Action<WeaponType> onWeaponChanged;
    public WeaponType CurrentWeaponType { get; private set; } = WeaponType.None;

    private void Awake()
    {
        if (playerShooting == null)
        {
            playerShooting = GetComponent<PlayerShooting>();
        }

        if(playerAnimation == null) { playerAnimation = GetComponent<PlayerAnimation>();}

        SetUpWeapon();
    }

    private void SetUpWeapon()
    {
        foreach (var config in weaponConfigs)
        {
            if (config.data == null || config.data.weaponPrefab == null) continue;

            IWeaponStrategy strategy = null;
            // INJECT 
            switch (config.strategyType)
            {
                case WeaponConfig.StrategyType.SingleShot:
                    strategy = new PistolWeapon();
                    break;
                case WeaponConfig.StrategyType.MultiShot:
                    strategy = new ShotgunWeapon();
                    break;
                case WeaponConfig.StrategyType.Throwable:
                    strategy = new BoomWeapon();
                    break;
            }

            strategy.Init(config.data); // Inject Data to empty new strategy ();
            availableWeaponStrategies.Add(strategy); // Add to the available List 
            // WEAPON VISUAL 
            GameObject weaponObj = Instantiate(config.data.weaponPrefab);

            AttachToSocket
                (weaponObj, backSocket, strategy.WeaponDataSO.backTransformData, strategy.WeaponDataSO.weaponScale);

            spawnedWeapons.Add(weaponObj);
        }
    }

    void Start()
    {
        if (availableWeaponStrategies.Count > 0)
        {
            EquipWeapon(0, false);
        }

        onWeaponChanged?.Invoke(WeaponType.None);
    }

    void Update()
    {
        if (availableWeaponStrategies.Count <= 0 || currentAction != WeaponAction.None) return;

        if (Input.GetKeyDown(KeyCode.R)) // Take/Put Back
        {
            ToggleWeapon();
        }

        if (Input.GetKeyDown(KeyCode.Q)) // Switch
        {
            SwitchNextWeapon();
        }
    }

    private void ToggleWeapon()
    {
        if (isGunInHand) // Gun On => Off
        {
            currentAction = WeaponAction.PutBack;
            playerAnimation.SetAimingStateAnimation(false);
            playerAnimation.TriggerDrawingAnimation();
        }
        else // Gun Off => On 
        {
            currentAction = WeaponAction.Draw;
            playerAnimation.SetShootLayer(true); // Back to Shoot Layer 
            playerAnimation.TriggerDrawingAnimation();
        }
    }

    public void AutoDrawGun()
    {
        if (!isGunInHand && currentAction == WeaponAction.None && availableWeaponStrategies.Count > 0)
        {
            currentAction = WeaponAction.Draw;
            playerAnimation.SetShootLayer(true);
            playerAnimation.TriggerDrawingAnimation();
        }
    }

    private void SwitchNextWeapon()
    {
        int nextWeaponIndex = (currentIndex + 1) % availableWeaponStrategies.Count;

        EquipWeapon(nextWeaponIndex, true);
    }

    private void EquipWeapon(int index, bool autoDraw)
    {
        if (index < 0 || index >= availableWeaponStrategies.Count) return;
        if (currentAction != WeaponAction.None) return;

        nextIndex = index; // Update the nextIndex = newIndex 

        if (isGunInHand) // Q -> isHoldingOldWeapon -> Change -> ChangeEvent 
        {
            if(currentIndex != nextIndex) // If current != the index of oldWeapon about to change 
            {
                currentAction = WeaponAction.Change;
                playerAnimation.SetAimingStateAnimation(false);
                playerAnimation.TriggerDrawingAnimation();
            }
        }

        else // Q -> is Not Holding Any Weapon -> Draw -> Draw Event 
        {
            currentIndex = nextIndex; 

            IWeaponStrategy newWeaponStrategy = availableWeaponStrategies[currentIndex];
            // Update NEW OVERRIDE ANIMATION 
            playerAnimation.UpdateAnimationOverride(newWeaponStrategy.WeaponDataSO.overrideController);

            if (autoDraw)
            {
                currentAction = WeaponAction.Draw;
                playerAnimation.SetShootLayer(true);
                playerAnimation.TriggerDrawingAnimation();
            }
        }
    }

    public void HandleDrawEvent()
    {
        if(currentAction == WeaponAction.Draw || currentAction == WeaponAction.Change)
        {
            GameObject weapon = spawnedWeapons[currentIndex];
            WeaponDataSO data = availableWeaponStrategies[currentIndex].WeaponDataSO;
            IWeaponStrategy strategy = availableWeaponStrategies[currentIndex];

            AttachToSocket(weapon, handSocket, data.handTransformData, data.weaponScale);

            WeaponVisual visual = weapon.GetComponent<WeaponVisual>();
            playerShooting.SetWeaponStrategy(strategy, visual);

            isGunInHand = true;
            currentAction = WeaponAction.None;

            CurrentWeaponType = weaponConfigs[currentIndex].weaponType;
            onWeaponChanged?.Invoke(CurrentWeaponType);
        }
    }

    public void HandlePutBackEvent()
    {
        if(currentAction == WeaponAction.PutBack || currentAction == WeaponAction.Change)
        {
            GameObject oldWeapon = spawnedWeapons[currentIndex];
            WeaponDataSO oldData = availableWeaponStrategies[currentIndex].WeaponDataSO;
            IWeaponStrategy strategy = availableWeaponStrategies[currentIndex];

            AttachToSocket(oldWeapon, backSocket, oldData.backTransformData, oldData.weaponScale);

            playerShooting.ClearWeapon();

            if(currentAction == WeaponAction.Change)
            {
                currentIndex = nextIndex; // Update Index 

                WeaponDataSO newData = availableWeaponStrategies[currentIndex].WeaponDataSO;

                // UPDATE NEW OVERRIDE ANIMATION 
                playerAnimation.UpdateAnimationOverride(newData.overrideController); // Update Override Anim
            }

            else if(currentAction == WeaponAction.PutBack)
            {
                isGunInHand = false;
                currentAction = WeaponAction.None;
                playerAnimation.SetShootLayer(false);

                CurrentWeaponType = WeaponType.None;
                onWeaponChanged?.Invoke(CurrentWeaponType);
            }
        }
    }

    public void HandleThrowEvent()
    {
        if (isGunInHand && weaponConfigs[currentIndex].strategyType == WeaponConfig.StrategyType.Throwable)
        {
            playerShooting.ExecuteDelayedThrow();

            GameObject grenadeVisual = spawnedWeapons[currentIndex];
            WeaponDataSO data = availableWeaponStrategies[currentIndex].WeaponDataSO;
            AttachToSocket(grenadeVisual, backSocket, data.backTransformData, data.weaponScale);

            isGunInHand = false;
            playerShooting.ClearWeapon();
            playerAnimation.SetShootLayer(false); 

            CurrentWeaponType = WeaponType.None;
            onWeaponChanged?.Invoke(CurrentWeaponType);
        }
    }

    private void AttachToSocket(GameObject weapon, Transform socket, WeaponTransformData data, float scale)
    {
        weapon.transform.SetParent(socket, false);
        weapon.transform.localPosition = data.localPosition;
        weapon.transform.localRotation = Quaternion.Euler(data.localRotation);
        weapon.transform.localScale = Vector3.one * scale;
    }
}
