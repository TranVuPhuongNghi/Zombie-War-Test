using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterAnimation : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    private static readonly int moveSpeedHash = Animator.StringToHash("Speed");
    private static readonly int hurtBaseHash = Animator.StringToHash("Base_Hurt");
    private static readonly int dieTriggerHash = Animator.StringToHash("Dead");

    public virtual bool IsBaseHurting
    {
        get
        {
            if (animator == null) return false;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.shortNameHash == hurtBaseHash && stateInfo.normalizedTime < 1.0f;
        }
    }


    protected virtual void Start()
    {
        if(animator == null)
        animator = GetComponent<Animator>();
    }

    public virtual void SetMoveSpeed(float speedPercent)
    {
        if (animator == null) return;

        if (IsBaseHurting)
        {
            animator.SetFloat(moveSpeedHash, 0f);
            return;
        }

        animator.SetFloat(moveSpeedHash , Mathf.Clamp01(speedPercent));
    }

    public virtual void TriggerTakeDamageAnimation()
    {
        if (animator == null) return;

        if (IsBaseHurting)
        {
            animator.SetFloat(moveSpeedHash, 0f);
            return;
        }

        animator.CrossFadeInFixedTime(hurtBaseHash, 0.2f, 0); 
    }

    public virtual void TriggerDieAnimation()
    {
        if (animator == null) return;
        animator.CrossFadeInFixedTime(dieTriggerHash, 0.2f, 0);
    }
}
