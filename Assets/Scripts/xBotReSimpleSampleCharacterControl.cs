using UnityEngine;
using System.Collections;

public class xBotReSimpleSampleCharacterControl : MonoBehaviour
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
    public float attackRange = 5f; // Increased attack range to allow pebble casting

    private enum EnemyState { Patrolling, Chasing, Attacking }
    private EnemyState currentState;

    public float attackCooldown = 2f;
    private float lastAttackTime;
    private bool isAttacking;
    private bool isWaiting = false;

    private Animator animator;
    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    private static readonly int CatchFlamingHash = Animator.StringToHash("isCatchFlaming");

    // New HP variables
    public int maxHealth = 100;
    private int currentHealth;
    HealthBar healthBar;
    // Pebbling-related variables
    private static readonly int PebblingHash = Animator.StringToHash("Pebbling");
    private bool isPebblingActive = false;

    // Pebble ability variables
    public GameObject pebblePrefab;
    public float pebbleSpeed = 10f;
    public float pebbleCooldown = 3f; // Cooldown for pebble ability
    private float lastPebbleTime;

    void Start()
    {
        // Existing initialization...
        StartCoroutine(PebblingRoutine());
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        healthBar = GetComponentInChildren<HealthBar>();

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }

        currentPatrolIndex = 0;
        currentState = EnemyState.Patrolling;

        // Initialize health
        currentHealth = maxHealth;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);
    }

    void Update()
    {
        // Prevent other behaviors while Pebbling
        if (isPebblingActive) return;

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
                if (distanceToPlayer <= detectionRange)
                {
                    currentState = EnemyState.Chasing;
                }
                break;

            case EnemyState.Chasing:
                ChasePlayer();
                if (distanceToPlayer <= attackRange && Time.time > lastAttackTime + attackCooldown)
                {
                    currentState = EnemyState.Attacking;
                }
                break;

            case EnemyState.Attacking:
                AttackPlayer(distanceToPlayer);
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

            // Ensure running animation is active while moving
            animator.SetBool(IsRunningHash, true);
        }
        else
        {
            // Stop running animation when close to the target point
            rb.linearVelocity = Vector3.zero;
            animator.SetBool(IsRunningHash, false);
        }

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.5f)
        {
            StartCoroutine(WaitAtPatrolPoint());
        }
    }
    private IEnumerator PebblingRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f); // Wait 7 seconds between Pebblings
            TriggerPebbling();
        }
    }
    private void TriggerPebbling()
    {
        if (isPebblingActive) return;

        isPebblingActive = true;
        rb.linearVelocity = Vector3.zero; // Stop movement
        animator.SetTrigger(PebblingHash);

        StartCoroutine(DoNothingAfterPebbling(2f)); // Enemy does nothing for 3 seconds
    }
    private IEnumerator DoNothingAfterPebbling(float duration)
    {
        yield return new WaitForSeconds(duration);

        // Wait for the Pebbling animation to end
        while (animator.GetCurrentAnimatorStateInfo(0).IsName("Pebble"))
        {
            yield return null;
        }

        ResetPebbling();
    }
    private void ResetPebbling()
    {
        animator.ResetTrigger(PebblingHash);
        isPebblingActive = false;
        currentState = EnemyState.Patrolling; // Resume default behavior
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

    void AttackPlayer(float distanceToPlayer)
    {
        rb.linearVelocity = Vector3.zero;

        animator.SetBool(IsRunningHash, false);

        if (!isAttacking)
        {
            isAttacking = true;
            lastAttackTime = Time.time;

            if (distanceToPlayer <= attackRange / 2f)
            {
                // Use catch flame at closer range
                animator.SetTrigger(CatchFlamingHash);
                StartCoroutine(DeactivateCatchFlameCollider1());
            }
            else if (Time.time > lastPebbleTime + pebbleCooldown)
            {
                // Use pebble at a distance
                CastPebble();
                lastPebbleTime = Time.time;
            }

            StartCoroutine(ResetAttack());
        }
    }

    private void CastPebble()
    {
        if (pebblePrefab == null || player == null) return;

        // Instantiate pebble
        GameObject pebble = Instantiate(pebblePrefab, transform.position + transform.forward, Quaternion.identity);
        Rigidbody rb = pebble.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            rb.linearVelocity = direction * pebbleSpeed;
        }

        // Add damage script to pebble
        PebbleDamage pebbleDamage = pebble.AddComponent<PebbleDamage>();
        pebbleDamage.damage = 50; // Set pebble damage

        Destroy(pebble, 2f); // Destroy pebble after 2 seconds
    }

    private IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;

        currentState = EnemyState.Chasing;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.UpdateHealthBar(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemy has died!");
        animator.SetBool(IsRunningHash, false);
        animator.SetTrigger("Death");

        if (catchFlameCollider1 != null)
        {
            catchFlameCollider1.SetActive(false);
        }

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

    public void EndAttack()
    {
        Debug.Log("EndAttack called!");
        isAttacking = false;

        animator.ResetTrigger(CatchFlamingHash);
        animator.Play("Idle"); // Force transition

        currentState = EnemyState.Chasing;
    }

}
