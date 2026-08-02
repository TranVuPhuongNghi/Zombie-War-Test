using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimation : CharacterAnimation
{
    private static readonly int attackTriggerHash = Animator.StringToHash("isAttacking");

    public void TriggerAttackAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(attackTriggerHash);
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
