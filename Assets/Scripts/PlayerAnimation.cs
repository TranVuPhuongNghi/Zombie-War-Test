using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : CharacterAnimation
{
    [SerializeField] private float layerChangeDuration = 0.2f;

    [SerializeField] private PlayerShooting playerShooting;

    private int drawHash = Animator.StringToHash("isDrawing");
    private int aimHash = Animator.StringToHash("isAiming");
    private int shootingTriggerHash = Animator.StringToHash("isShooting");
    private int throwingTriggerHash = Animator.StringToHash("isThrowing");

    private readonly int holdingHurtHash = Animator.StringToHash("Holding_Hurt");
    private readonly int aimHurtHash = Animator.StringToHash("Aim_Hurt");

    private int shootingLayerIndex;
    private Coroutine layerCoroutine;

    protected override void Start()
    {
        base.Start();
        shootingLayerIndex = animator.GetLayerIndex("Shooting Layer");

        if (shootingLayerIndex != -1)
        {
            animator.SetLayerWeight(shootingLayerIndex, 0f);
        }
    }

    public void TriggerDrawingAnimation()
    {
        if (animator == null) return;
        // AUDIO 
        AudioManager.Instance.PlaySFX(SoundType.Player_GunSwap, transform.position);

        animator.ResetTrigger(drawHash);
        animator.SetTrigger(drawHash);
    }

    public void SetAimingStateAnimation(bool isAiming)
    {
        if (animator == null) return;
        animator.SetBool(aimHash, isAiming);
    }

    public void TriggerShootingAnimation()
    {
        if (animator == null) return;
        animator.ResetTrigger(shootingTriggerHash);
        animator.SetTrigger(shootingTriggerHash);
    }

    public void TriggerThrowingAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(throwingTriggerHash);
    }

    public override void TriggerTakeDamageAnimation()
    {
        if (animator == null) return;
        // AUDIO 
        AudioManager.Instance.PlaySFX(SoundType.Player_Hurt, transform.position);

        bool isHoldingGun = (shootingLayerIndex != -1) && (animator.GetLayerWeight(shootingLayerIndex) > 0.5f);

        if (!isHoldingGun)
        {
            base.TriggerTakeDamageAnimation(); // LOCOMOTION HURT
        }
        else if (!playerShooting.IsAiming)
        {
            // HOLDING WEAPON HURT
            animator.CrossFadeInFixedTime(holdingHurtHash, 0.2f, shootingLayerIndex);
        }
        else // AIM -> Animation Override 
        {
            // AIMING HURT
            animator.CrossFadeInFixedTime(aimHurtHash, 0.2f, shootingLayerIndex);
        }
    }

    public override void TriggerDieAnimation() // OVERRIDE
    {
        AudioManager.Instance.PlaySFX(SoundType.Player_Death, transform.position); // AUDIO

        if (TryGetComponent<CharacterController>(out var characterController))
        {
            characterController.enabled = false;
        }

        if (animator != null && shootingLayerIndex != -1)
        {
            if (layerCoroutine != null) StopCoroutine(layerCoroutine);
            animator.SetLayerWeight(shootingLayerIndex, 0f);
        }

        base.TriggerDieAnimation();
    }

    public void UpdateAnimationOverride(AnimatorOverrideController overrideController)
    {
        if(animator != null && overrideController != null)
        {
            animator.runtimeAnimatorController = overrideController;
        }
    }

    public virtual void SetShootLayer(bool isShooting) 
    {
        if (animator == null || shootingLayerIndex == -1) return;

        float targetWeight = isShooting ? 1f : 0f;

        if (layerCoroutine != null) { StopCoroutine(layerCoroutine); }

        layerCoroutine = StartCoroutine(SmoothLayerRoutine(targetWeight));
    }

    private IEnumerator SmoothLayerRoutine(float targetWeight)
    {
        float currentWeight = animator.GetLayerWeight(shootingLayerIndex);

        float elapsedTime = 0f;

        while (elapsedTime < layerChangeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / layerChangeDuration;

            float value = Mathf.Lerp(currentWeight, targetWeight, t);

            animator.SetLayerWeight(shootingLayerIndex, value);
            yield return null;
        }

        animator.SetLayerWeight(shootingLayerIndex, targetWeight);
        layerCoroutine = null;
    }
}
