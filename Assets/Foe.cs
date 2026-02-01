using UnityEngine;
using System.Collections;

public class EnemyScript_NoNavMesh : MonoBehaviour
{
    public ParticleSystem catchFlameParticle;
    public GameObject catchFlameCollider1;

    public Transform[] patrolPoints;
    private int currentPatrolIndex;

    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    private Rigidbody rb;

    public Transform player;
    public float detectionRange = 10f;
    public float attackRange = 2f;

    private enum EnemyState { Patrolling, Chasing, Attacking }
    private EnemyState currentState;

    public float attackCooldown = 2f;
    private float lastAttackTime;
    private bool isAttacking;
    private bool isWaiting = false;

    private Animator animator;
    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    private static readonly int CatchFlamingHash = Animator.StringToHash("isCatchFlaming");

    public int maxHealth = 100;
    private int currentHealth;
    HealthBar healthBar;

    private reSimpleSampleCharacterControl playerScript;
    private bool hasRegisteredCombat = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        healthBar = GetComponentInChildren<HealthBar>();
        playerScript = player.GetComponent<reSimpleSampleCharacterControl>();

        currentPatrolIndex = 0;
        currentState = EnemyState.Patrolling;

        currentHealth = maxHealth;
        if (healthBar != null)
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }

    void Update()
    {
        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        float distanceToPlayer = Vector3.Distance(player.position, transform.position);

        switch (currentState)
        {
            case EnemyState.Patrolling:
                Patrol();

                if (distanceToPlayer <= detectionRange &&
                    !playerScript.isStealthed)
                {
                    currentState = EnemyState.Chasing;
                    RegisterCombat();
                }
                break;

            case EnemyState.Chasing:
                ChasePlayer();

                if (distanceToPlayer <= attackRange &&
                    Time.time > lastAttackTime + attackCooldown)
                {
                    currentState = EnemyState.Attacking;
                }
                break;

            case EnemyState.Attacking:
                AttackPlayer();
                break;
        }
    }

    void Patrol()
    {
        if (patrolPoints.Length == 0 || isWaiting) return;

        Transform targetPoint = patrolPoints[currentPatrolIndex];
        Vector3 direction = (targetPoint.position - transform.position).normalized;

        if (direction.magnitude > 0.1f)
        {
            rb.linearVelocity = direction * patrolSpeed;
            transform.LookAt(targetPoint);
            animator.SetBool(IsRunningHash, true);
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
            animator.SetBool(IsRunningHash, false);
        }

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.5f)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        isWaiting = true;
        rb.linearVelocity = Vector3.zero;
        animator.SetBool(IsRunningHash, false);

        yield return new WaitForSeconds(2.5f);

        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        isWaiting = false;
    }

    void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;
        transform.LookAt(player);
        animator.SetBool(IsRunningHash, true);
    }

    void AttackPlayer()
    {
        rb.linearVelocity = Vector3.zero;
        animator.SetBool(IsRunningHash, false);

        if (!isAttacking)
        {
            isAttacking = true;
            lastAttackTime = Time.time;

            animator.SetTrigger(CatchFlamingHash);
            StartCoroutine(DeactivateCatchFlameCollider1());
        }
    }

    public void EndAttack()
    {
        isAttacking = false;
        animator.ResetTrigger(CatchFlamingHash);
        animator.Play("Idle");
        currentState = EnemyState.Chasing;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (healthBar != null)
            healthBar.UpdateHealthBar(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        UnregisterCombat();

        animator.SetBool(IsRunningHash, false);
        animator.SetTrigger("Death");

        if (catchFlameCollider1 != null)
            catchFlameCollider1.SetActive(false);

        this.enabled = false;
        rb.linearVelocity = Vector3.zero;

        Destroy(gameObject, 2f);
    }

    private IEnumerator DeactivateCatchFlameCollider1()
    {
        yield return new WaitForSeconds(1f);
        catchFlameCollider1.SetActive(true);
        catchFlameParticle.Play();
        yield return new WaitForSeconds(0.5f);
        catchFlameCollider1.SetActive(false);
    }

    void RegisterCombat()
    {
        if (hasRegisteredCombat) return;

        reSimpleSampleCharacterControl.enemiesInCombat++;
        playerScript.isInCombat = true;
        hasRegisteredCombat = true;
    }

    void UnregisterCombat()
    {
        if (!hasRegisteredCombat) return;

        reSimpleSampleCharacterControl.enemiesInCombat =
            Mathf.Max(0, reSimpleSampleCharacterControl.enemiesInCombat - 1);

        playerScript.isInCombat =
            reSimpleSampleCharacterControl.enemiesInCombat > 0;

        hasRegisteredCombat = false;
    }
}
