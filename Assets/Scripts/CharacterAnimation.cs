using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterAnimation : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    private int moveSpeedHash = Animator.StringToHash("Speed");
    protected int hurtTriggerHash = Animator.StringToHash("Hurt");
    private int dieTriggerHash = Animator.StringToHash("Die");

    protected virtual void Start()
    {
        if(animator == null)
        animator = GetComponent<Animator>();
    }

    public virtual void SetMoveSpeed(float speedPercent)
    {
        if (animator == null) return;
        animator.SetFloat(moveSpeedHash , Mathf.Clamp01(speedPercent));
    }

    public virtual void TriggerTakeDamageAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(hurtTriggerHash);
    }

    public virtual void TriggerDieAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(dieTriggerHash);
    }
}
