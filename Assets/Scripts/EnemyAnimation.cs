using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimation : CharacterAnimation
{
    private int attackTriggerHash = Animator.StringToHash("isAttacking");

    public void TriggerAttackAnimation()
    {
        if (animator == null) return;
        animator.SetTrigger(attackTriggerHash);
    }
}
