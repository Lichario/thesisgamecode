using UnityEngine;
using System.Collections;

public class FoeTimur : MonoBehaviour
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
    private bool isWaiting = false;

    private Animator animator;
    private static readonly int IsRunningHash = Animator.StringToHash("isRunning");
    private static readonly int CatchFlamingHash = Animator.StringToHash("isCatchFlaming");

    public int maxHealth = 10;
    private int currentHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        currentPatrolIndex = 0;
        currentState = EnemyState.Patrolling;

        // Initialize health
        currentHealth = maxHealth;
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

        yield return new WaitForSeconds(4f);

        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
        isWaiting = false;
    }

    void ChasePlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * chaseSpeed;
        transform.LookAt(player);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"Enemy took {damage} damage. Current HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemy has disappeared!");
        gameObject.SetActive(false); // Deactivate the enemy
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CatchFlameCollider") || other.CompareTag("Pebble"))
        {
            TakeDamage(10);
        }
    }
}
