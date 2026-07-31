using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : CharacterAnimation
{
    [SerializeField] private float layerChangeDuration = 0.2f;

    private int drawHash = Animator.StringToHash("isDrawing");
    private int aimHash = Animator.StringToHash("isAiming");
    private int shootingTriggerHash = Animator.StringToHash("isShooting");
    private int throwingTriggerHash = Animator.StringToHash("isThrowing");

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

    public void TriggerDrawAnimation()
    {
        if (animator == null) return;

        animator.ResetTrigger(drawHash);
        animator.SetTrigger(drawHash);
    }

    public void SetAimingState(bool isAiming)
    {
        if (animator == null) return;
        animator.SetBool(aimHash, isAiming);
    }

    public void TriggerShoot()
    {
        if (animator == null) return;
        animator.ResetTrigger(shootingTriggerHash);
        animator.SetTrigger(shootingTriggerHash);
    }

    public void TriggerThrowGrenade()
    {
        if (animator == null) return;
        animator.SetTrigger(throwingTriggerHash);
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
