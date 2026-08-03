using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAIController : MonoBehaviour
{
    public enum EnemyState { Idle, Walking, Stopping}

    [SerializeField] private float attackRange;
    [SerializeField] private float continueChasingRange;
    [SerializeField] private float spawnedIdleDuration;
    [SerializeField] private float rotationSpeed;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyAnimation enemyAnimation;
    [SerializeField] private HealthSystem healthSystem;
    [SerializeField] private EnemyAttack enemyAttack;

    private Transform playerTransform;
    private EnemyState currentState;
    private float stateTimer;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if(enemyAnimation == null) enemyAnimation = GetComponent<EnemyAnimation>();
        if(healthSystem == null) healthSystem = GetComponent<HealthSystem>();
    }

    private void OnEnable()
    {
        if(healthSystem != null)
        {
            healthSystem.OnDeath += HandleDeath;
        }

        if (playerTransform == null)
        {
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            if (target != null) { playerTransform = target.transform; }
        }

        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
            agent.Warp(transform.position);
        }

        stateTimer = spawnedIdleDuration;
        ChangeState(EnemyState.Idle);
    }

    private void OnDisable()
    {
        if(healthSystem != null)
        {
            healthSystem.OnDeath -= HandleDeath;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (healthSystem == null || healthSystem.IsDead || playerTransform == null) return;

        if (enemyAnimation != null && (enemyAnimation.IsBaseHurting || enemyAnimation.IsAttacking))
        {
            if (agent != null && agent.enabled)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero; 
            }
            enemyAnimation.SetMoveSpeed(0f);

            RotateTowardTarget();
            return; 
        }

        switch (currentState)
        {
            case EnemyState.Idle: HandleIdle(); break;
            case EnemyState.Walking: HandleWalking(); break;
            case EnemyState.Stopping: HandleStopping(); break;
        }

        UpdateMovementAnimation();
    }

    private void ChangeState(EnemyState newState)
    {
        currentState = newState;

        if (agent != null && agent.enabled)
        {
            // Agent Handle Rotation when Walking 
            agent.updateRotation = (newState == EnemyState.Walking);
        }
    }

    private void RotateTowardTarget()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
                );
        }
    }

    private void HandleIdle()
    {
        agent.isStopped = true;
        RotateTowardTarget();

        stateTimer -= Time.deltaTime;

        if(stateTimer <= 0f)
        {
            ChangeState(EnemyState.Walking);
        }
    }

    private void HandleWalking()
    {
        agent.isStopped = false;
        agent.SetDestination(playerTransform.position);

        float sqrDistanceToPlayer = (playerTransform.position - transform.position).sqrMagnitude;

        if(sqrDistanceToPlayer <= attackRange * attackRange)
        {
            ChangeState(EnemyState.Stopping);
        }
    }

    private void HandleStopping()
    {
        agent.isStopped = true;
        RotateTowardTarget();

        if(enemyAttack != null)
        {
            enemyAttack.TryAttack(playerTransform);
        }

        ReturnBackToChase();
    }

    private void ReturnBackToChase()
    {
        float sqrDistanceToPlayer = (playerTransform.position - transform.position).sqrMagnitude;
        // Just when Player go away too far -> Chase 
        if(sqrDistanceToPlayer > continueChasingRange * continueChasingRange)
        {
            ChangeState(EnemyState.Walking);
        }
    }

    private void UpdateMovementAnimation()
    {
        if (enemyAnimation == null) return;

        float speedPercent = agent.velocity.magnitude / agent.speed;
        enemyAnimation.SetMoveSpeed(speedPercent);
    }

    private void HandleDeath()
    {
        if(agent != null && agent.enabled)
        {
            agent.isStopped = true;
            agent.enabled = false;  
        }
    }
}
