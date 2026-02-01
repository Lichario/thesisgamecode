using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;
using System.Threading;

public class reSimpleSampleCharacterControl : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private Animator animator = null;
    [SerializeField] private Rigidbody rigidBody = null;
    [SerializeField] public GameObject breaking;
    [SerializeField] public Transform rayStart;
    [SerializeField] public int score = 9959;
    [SerializeField] public TextMeshProUGUI scoreText;

    [SerializeField] public GameObject catchFlameCollider;
    [SerializeField] public ParticleSystem catchFlameParticle;
    [SerializeField] public GameObject pebbleCollider;
    [HideInInspector]
    public bool insideAuraMagic = false;

    [Header("Attack Settings")]
    [SerializeField] private int attackDamage = 20;

    [Header("Sound Settings")]
    [SerializeField] private AudioClip destructionSound;
    [Range(0f, 1f)][SerializeField] private float destructionSoundVolume = 1.0f;

    private AudioSource audioSource;
    private bool isRolling = false;
    private bool isCatchFlaming = false;
    private bool isCastingPebble = false;
    private bool isBacksteping = false;
    private bool isHealing = false;
    private bool isTaking = false;
    private bool canCollectHeal = false;
    private float spaceHoldTime = 0f;
    private bool speedDoubled = false;

    private bool isPebbleOnCooldown = false;

    [SerializeField] private TextMeshProUGUI interactText;

    private Collider characterCollider;

    // ================= STEALTH ADDITION =================
    [Header("Stealth")]
    public bool isStealthed = false;
    // ===================================================

    // ================= STEALTH ATTACK ADDITION =================
    [Header("Stealth Attack")]
    [SerializeField] private int stealthAttackDamage = 120;
    private bool isStealthAttacking = false;
    // ==========================================================

    // ================= COMBAT FLAG =================
    [Header("Combat")]
    public static int enemiesInCombat = 0;
    public bool isInCombat = false; // updated by enemies
    // =================================================

    private void Awake()
    {
        if (!animator) { animator = GetComponent<Animator>(); }
        if (!rigidBody) { rigidBody = GetComponent<Rigidbody>(); }

        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
        score = 9959;

        characterCollider = GetComponent<Collider>();

        if (scoreText != null)
        {
            scoreText.text = $"{score} training arc targets destroyed";
        }

        if (interactText != null)
        {
            interactText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        AnimatorStateInfo currentAnimationState = animator.GetCurrentAnimatorStateInfo(0);

        isRolling = currentAnimationState.IsName("Rolling");
        isCatchFlaming = currentAnimationState.IsName("CatchFlaming");
        isCastingPebble = currentAnimationState.IsName("Pebble");
        isBacksteping = currentAnimationState.IsName("Backstep");
        isHealing = currentAnimationState.IsName("Heal");
        isTaking = currentAnimationState.IsName("Taking");

        // ================= STEALTH TOGGLE =================
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (!isInCombat) // <-- Prevent entering stealth during combat
            {
                isStealthed = !isStealthed;
                Debug.Log("Stealth: " + isStealthed);
            }
            else
            {
                Debug.Log("Cannot enter stealth while in combat!");
            }
        }
        // =================================================

        // ================= STEALTH ATTACK INPUT =================
        if (Input.GetKeyDown(KeyCode.F) && isStealthed && !isCatchFlaming && !isStealthAttacking && !isPebbleOnCooldown)
        {
            isStealthAttacking = true;
            animator.SetTrigger("CatchFlaming");
            isPebbleOnCooldown = true;
            StartCoroutine(StealthCatchFlameAttack());
        }
        // ========================================================

        if (isBacksteping || isHealing || isTaking || isCatchFlaming)
        {
            return;
        }

        if (insideAuraMagic)
        {
            animator.SetFloat("Speed", 0);
            animator.SetFloat("Horizontal", 0);
            animator.SetFloat("Vertical", 0);
            return;
        }

        if (Input.GetKey(KeyCode.Space) && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping && !isPebbleOnCooldown)
        {
            spaceHoldTime += Time.deltaTime;

            if (spaceHoldTime >= 0.5f && !speedDoubled)
            {
                speedDoubled = true;
                moveSpeed *= 1.5f;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space) && !isStealthed && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping && !isPebbleOnCooldown)
        {
            if (spaceHoldTime <= 0.4f)
            {
                if (moveSpeed >= 1f)
                {
                    animator.SetTrigger("Rolling");
                    isPebbleOnCooldown = true;
                    StartCoroutine(DeactivateRollingTrigger());
                }
                else if (moveSpeed <= 0.9f)
                {
                    animator.SetTrigger("Backstep");
                    isPebbleOnCooldown = true;
                    StartCoroutine(DeactivateBackstepTrigger());
                }
            }

            spaceHoldTime = 0f;

            if (speedDoubled)
            {
                speedDoubled = false;
                moveSpeed /= 1.5f;
            }
        }

        if (Input.GetMouseButtonDown(0) && !isStealthed && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping && !isPebbleOnCooldown)
        {
            animator.SetTrigger("CatchFlaming");
            isPebbleOnCooldown = true;
            StartCoroutine(DeactivateCatchFlameCollider());
        }

        if (Input.GetMouseButtonDown(1) && !isStealthed && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping && !isPebbleOnCooldown)
        {
            animator.SetTrigger("Pebbling");
            StartCoroutine(DeactivatePebbleCollider());
        }

        if (Input.GetKey(KeyCode.Space) && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping)
        {
            spaceHoldTime += Time.deltaTime;

            if (spaceHoldTime >= 0.5f && !speedDoubled && Input.GetAxis("Vertical") >= 0)
            {
                speedDoubled = true;
                moveSpeed *= 1.5f;
            }
        }
        else
        {
            spaceHoldTime = 0f;

            if (speedDoubled)
            {
                speedDoubled = false;
                moveSpeed /= 1.5f;
            }
        }

        if (Input.GetKey(KeyCode.E) && !isRolling && !isCastingPebble && !isCatchFlaming && !isHealing && !isBacksteping && canCollectHeal && !isPebbleOnCooldown)
        {
            isPebbleOnCooldown = true;
            animator.SetTrigger("Taking");
            StartCoroutine(DeactivateTakingTrigger());
        }
    }

    private void FixedUpdate()
    {
        ApplyGravity();

        if (isHealing || isCastingPebble || isCatchFlaming || isTaking)
        {
            return;
        }

        if (isRolling)
        {
            RollForward();
        }
        else if (isBacksteping)
        {
            DodgeBackward();
        }
        else
        {
            DirectUpdate();
        }

        if (isRolling || isBacksteping)
        {
            if (characterCollider != null && characterCollider.enabled)
            {
                characterCollider.enabled = false;
            }
        }
        else
        {
            if (characterCollider != null && !characterCollider.enabled)
            {
                characterCollider.enabled = true;
            }
        }
    }

    private void DodgeBackward()
    {
        Vector3 dodgeDirection = -transform.forward;
        float dodgeSpeed = 0.9f;
        Vector3 newPosition = rigidBody.position + dodgeDirection * dodgeSpeed * Time.fixedDeltaTime;
        rigidBody.MovePosition(newPosition);
    }

    private void ApplyGravity()
    {
        if (!rigidBody.isKinematic)
        {
            rigidBody.AddForce(Physics.gravity, ForceMode.Acceleration);
        }
    }

    private void RollForward()
    {
        Vector3 rollDirection = transform.forward;
        float rollSpeed = 0.6f;
        Vector3 newPosition = rigidBody.position + rollDirection * rollSpeed * Time.fixedDeltaTime;
        rigidBody.MovePosition(newPosition);
    }

    private void DirectUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        Transform camera = Camera.main.transform;

        Vector3 forwardDirection = camera.forward;
        Vector3 rightDirection = camera.right;

        forwardDirection.y = 0;
        rightDirection.y = 0;

        Vector3 direction = forwardDirection * v + rightDirection * h;

        float baseSpeed = 0f;

        if (v > 0 && h == 0)
            baseSpeed = 1.25f;
        else if (v < 0 && h == 0)
            baseSpeed = 0.75f;
        else if (h != 0 && v == 0)
            baseSpeed = 1f;
        else if (v > 0 && h != 0)
            baseSpeed = 1.125f;
        else if (v < 0 && h != 0)
            baseSpeed = 0.5f;

        if (v >= 0)
            moveSpeed = baseSpeed * (speedDoubled ? 1.5f : 1f);
        else
            moveSpeed = baseSpeed;

        direction = direction.normalized * moveSpeed * Time.fixedDeltaTime;
        Quaternion targetRotation = Quaternion.LookRotation(forwardDirection, Vector3.up);
        rigidBody.MovePosition(rigidBody.position + direction);
        rigidBody.MoveRotation(Quaternion.Slerp(rigidBody.rotation, targetRotation, Time.fixedDeltaTime * 10f));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HealCollectible"))
        {
            canCollectHeal = true;
            interactText.gameObject.SetActive(true);
        }

        if (isRolling && other.CompareTag("Destroyable"))
        {
            HandleDestructibleItem(other);
        }

        if (catchFlameCollider.activeSelf)
        {
            if (other.CompareTag("Foe"))
            {
                HandleEnemyHit(other);
                HandleBossHit(other);
            }
            else if (other.CompareTag("Destroyable"))
            {
                HandleDestructibleItem(other);
            }
        }

        // ================= STEALTH DAMAGE OVERRIDE =================
        if (isStealthAttacking && catchFlameCollider.activeSelf && other.CompareTag("Foe"))
        {
            var enemy = other.GetComponent<EnemyScript_NoNavMesh>();
            if (enemy != null)
            {
                enemy.TakeDamage(stealthAttackDamage);
            }
        }

        if (isStealthAttacking && catchFlameCollider.activeSelf && other.CompareTag("Boss"))
        {
            var boss = other.GetComponent<xBotReSimpleSampleCharacterControl>();
            if (boss != null)
            {
                boss.TakeDamage(stealthAttackDamage);
            }
        }
        // ===========================================================
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("HealCollectible"))
        {
            canCollectHeal = false;
            interactText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name.Contains("AuraMagic"))
            insideAuraMagic = true;
    }

    private void HandleEnemyHit(Collider enemyCollider)
    {
        var enemyScript = enemyCollider.GetComponent<EnemyScript_NoNavMesh>();

        if (enemyScript != null)
        {
            enemyScript.TakeDamage(attackDamage);
        }
    }

    private void HandleBossHit(Collider enemyCollider)
    {
        var enemyScript = enemyCollider.GetComponent<xBotReSimpleSampleCharacterControl>();

        if (enemyScript != null)
        {
            enemyScript.TakeDamage(attackDamage);
        }
    }

    private void HandleDestructibleItem(Collider other)
    {
        GameObject g = Instantiate(breaking, rayStart.position, Quaternion.identity);
        Destroy(g, 2f);

        if (destructionSound != null)
        {
            PlaySoundAtPosition(destructionSound, other.transform.position);
        }

        Destroy(other.gameObject);
        IncreaseScore();
    }

    private void PlaySoundAtPosition(AudioClip clip, Vector3 position)
    {
        GameObject tempAudioSource = new GameObject("TempAudio");
        tempAudioSource.transform.position = position;

        AudioSource tempAudio = tempAudioSource.AddComponent<AudioSource>();
        tempAudio.clip = clip;
        tempAudio.spatialBlend = 1.0f;
        tempAudio.volume = destructionSoundVolume;
        tempAudio.Play();

        Destroy(tempAudioSource, clip.length);
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = $"{score} training arc targets destroyed";
    }

    private IEnumerator DeactivateRollingTrigger()
    {
        yield return new WaitForSeconds(0.1f);
        animator.ResetTrigger("Rolling");
        yield return new WaitForSeconds(0.5f);
        isPebbleOnCooldown = false;
    }

    private IEnumerator DeactivateBackstepTrigger()
    {
        yield return new WaitForSeconds(0.1f);
        animator.ResetTrigger("Backstep");
        yield return new WaitForSeconds(0.5f);
        isPebbleOnCooldown = false;
    }

    private IEnumerator DeactivateTakingTrigger()
    {
        yield return new WaitForSeconds(0.1f);
        animator.ResetTrigger("Taking");
        canCollectHeal = false;
        interactText.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        isPebbleOnCooldown = false;
    }

    private IEnumerator DeactivateCatchFlameCollider()
    {
        yield return new WaitForSeconds(0.3f);

        if (isCatchFlaming)
        {
            catchFlameCollider.SetActive(true);
            catchFlameParticle.Play();
        }

        yield return new WaitForSeconds(0.5f);

        catchFlameCollider.SetActive(false);
        animator.ResetTrigger("CatchFlaming");
        isPebbleOnCooldown = false;
    }

    private IEnumerator DeactivatePebbleCollider()
    {
        pebbleCollider.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        isPebbleOnCooldown = true;
        pebbleCollider.SetActive(false);
        animator.ResetTrigger("Pebbling");
        yield return new WaitForSeconds(0.5f);
        isPebbleOnCooldown = false;
    }

    // ================= STEALTH ATTACK COROUTINE =================
    private IEnumerator StealthCatchFlameAttack()
    {
        yield return new WaitForSeconds(0.25f);

        catchFlameCollider.SetActive(true);
        catchFlameParticle.Play();

        yield return new WaitForSeconds(0.5f);

        catchFlameCollider.SetActive(false);
        animator.ResetTrigger("CatchFlaming");

        // delayed stealth exit
        isStealthed = false;

        isStealthAttacking = false;
        isPebbleOnCooldown = false;
    }
    // ===========================================================

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Death"))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
