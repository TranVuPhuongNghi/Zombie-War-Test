using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : CharacterAnimation
{
    private static readonly int attackHash = Animator.StringToHash("isAttacking");

    public virtual bool IsAttacking
    {
        get
        {
            if (animator == null) return false;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return (stateInfo.shortNameHash == attackHash || stateInfo.IsTag("Attack")) && stateInfo.normalizedTime < 1.0f;
        }
    }

    public void TriggerAttackAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(attackHash);
    }

    public override void TriggerTakeDamageAnimation()
    {
        AudioManager.Instance.PlaySFX(SoundType.Enemy_Hurt, transform.position); // AUDIO

        base.TriggerTakeDamageAnimation();
    }

    public override void TriggerDieAnimation()
    {
        AudioManager.Instance.PlaySFX(SoundType.Enemy_Death, transform.position); // AUDIO

        if (TryGetComponent<NavMeshAgent>(out NavMeshAgent navMash))
        {
            navMash.enabled = false;
        }

        base.TriggerDieAnimation();
    }
}
