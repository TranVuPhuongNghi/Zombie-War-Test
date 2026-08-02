using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI weaponText;
    [SerializeField] private TextMeshProUGUI enemyCountText;

    [SerializeField] private HealthSystem playerHealthSystem;
    [SerializeField] private WeaponManager playerWeaponManager;

    // Start is called before the first frame update
    void Start()
    {
        SetUpUI();
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        if (playerHealthSystem != null)
        {
            playerHealthSystem.OnHealthChange += UpdateHealthUI;
        }

        if (playerWeaponManager != null)
        {
            playerWeaponManager.onWeaponChanged += UpdateWeaponUI;
        }

        if (EnemyAISpawner.Instance != null)
        {
            EnemyAISpawner.Instance.OnEnemyCountChanged += UpdateEnemyCountUI;
        }
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    private void UnsubscribeEvents()
    {
        if (playerHealthSystem != null)
        {
            playerHealthSystem.OnHealthChange -= UpdateHealthUI;
        }

        if (playerWeaponManager != null)
        {
            playerWeaponManager.onWeaponChanged -= UpdateWeaponUI;
        }

        if (EnemyAISpawner.Instance != null)
        {
            EnemyAISpawner.Instance.OnEnemyCountChanged -= UpdateEnemyCountUI;
        }
    }

    public void SetUpUI()
    {
        if (playerHealthSystem != null)
        {
            UpdateHealthUI(playerHealthSystem.CurrentHealth, playerHealthSystem.MaxHealth);
        }

        if (playerWeaponManager != null)
        {
            UpdateWeaponUI(playerWeaponManager.CurrentWeaponType);
        }

        if (EnemyAISpawner.Instance != null)
        {
            UpdateEnemyCountUI(EnemyAISpawner.Instance.CurrentEnemyCount);
        }
    }

    private void UpdateHealthUI(float currentHealth, float maxHealth)
    {
        if (healthText == null) return;

        healthText.SetText("Health: {0}", Mathf.CeilToInt(currentHealth));
    }

    private void UpdateWeaponUI(WeaponType weaponType)
    {
        if (weaponText == null) return;

        string weaponName = "None"; 

        switch (weaponType)
        {
            case WeaponType.Pistol:
                weaponName = "Pistol";
                break;

            case WeaponType.Shotgun:
                weaponName = "Shotgun";
                break;
            case WeaponType.Grenade:
                weaponName = "Grenade";
                break;

            default:
                weaponName = "None";
                break;
        }

        weaponText.text = $"Weapon: {weaponName}";
    }

    private void UpdateEnemyCountUI(int count)
    {
        if (enemyCountText == null) return;

        enemyCountText.SetText("Enemies: {0}", count);
    }
}
