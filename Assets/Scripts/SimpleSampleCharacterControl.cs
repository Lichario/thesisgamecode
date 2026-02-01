using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimpleSampleCharacterControl : MonoBehaviour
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

    [Header("Sound Settings")]
    [SerializeField] private AudioClip destructionSound;
    [Range(0f, 1f)][SerializeField] private float destructionSoundVolume = 1.0f; // Slider for volume control

    private AudioSource audioSource;
    private bool isRolling = false;
    private bool isCatchFlaming = false;

    [Header("Damage Settings")]
    [SerializeField] private int rollDamage = 10;
    [SerializeField] private int catchFlameDamage = 25;

    private void Awake()
    {
        if (!animator) { animator = GetComponent<Animator>(); }
        if (!rigidBody) { rigidBody = GetComponent<Rigidbody>(); }

        audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
        score = 9959;

        if (scoreText != null)
        {
            scoreText.text = $"{score} training arc targets destroyed";
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Death"))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    private void Update()
    {
        AnimatorStateInfo currentAnimationState = animator.GetCurrentAnimatorStateInfo(0);

        // Check if the current animation state is Rolling or CatchFlaming
        isRolling = currentAnimationState.IsName("Rolling");
        isCatchFlaming = currentAnimationState.IsName("CatchFlaming");

        // Handle Rolling
        if (Input.GetKeyDown(KeyCode.Space) && !isRolling)
        {
            animator.SetTrigger("Rolling");
        }

        if (isRolling)
        {
            animator.ResetTrigger("Rolling");
        }

        // Handle CatchFlaming
        if (Input.GetMouseButtonDown(0) && !isRolling && !isCatchFlaming)
        {
            animator.SetTrigger("CatchFlaming");

            // Start coroutine to deactivate collider after the animation ends
            StartCoroutine(DeactivateCatchFlameCollider());
        }

        if (isCatchFlaming && !isRolling)
        {
            animator.ResetTrigger("CatchFlaming");
        }
    }

    private IEnumerator DeactivateCatchFlameCollider()
    {
        yield return new WaitForSeconds(1.0f);
        catchFlameCollider.SetActive(true);
        catchFlameParticle.Play();
        yield return new WaitForSeconds(1.0f);
        catchFlameCollider.SetActive(false);
    }

    private void FixedUpdate()
    {
        // Apply consistent gravity manually
        ApplyGravity();

        if (isRolling)
        {
            RollForward();
        }
        else if (isCatchFlaming)
        {
            // CatchFlame logic can be handled here if needed
        }
        else
        {
            DirectUpdate();
        }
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
        float rollSpeed = 0.5f;

        Vector3 newPosition = rigidBody.position + rollDirection * rollSpeed * Time.fixedDeltaTime;
        rigidBody.MovePosition(newPosition);
    }

    private void DirectUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        Transform camera = Camera.main.transform;
        Vector3 direction = camera.forward * v + camera.right * h;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction = direction.normalized * moveSpeed * Time.fixedDeltaTime;
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);

            rigidBody.MovePosition(rigidBody.position + direction);
            rigidBody.MoveRotation(Quaternion.Slerp(rigidBody.rotation, targetRotation, Time.fixedDeltaTime * 10f));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check for Rolling action dealing damage to "Enemy"
        if (isRolling && other.CompareTag("Foe"))
        {
            DealDamageToEnemy(other.gameObject, rollDamage);
        }

        // Check for CatchFlameCollider dealing damage to "Enemy"
        if (catchFlameCollider.activeSelf && other.CompareTag("Foe"))
        {
            DealDamageToEnemy(other.gameObject, catchFlameDamage);
        }

        // Handle destroyable objects
        if (isRolling && other.CompareTag("Destroyable"))
        {
            HandleDestructibleItem(other);
        }
    }

    private void DealDamageToEnemy(GameObject enemy, int damage)
    {
        // Check if the enemy has an EnemyScript_NoNavMesh component
        if (enemy.TryGetComponent(out EnemyScript_NoNavMesh enemyScript))
        {
            enemyScript.TakeDamage(damage);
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

        // Destroy the breakable item
        Destroy(other.gameObject);

        // Increase the score
        IncreaseScore();
    }

    private void PlaySoundAtPosition(AudioClip clip, Vector3 position)
    {
        GameObject tempAudioSource = new GameObject("TempAudio");
        tempAudioSource.transform.position = position;

        AudioSource tempAudio = tempAudioSource.AddComponent<AudioSource>();
        tempAudio.clip = clip;
        tempAudio.spatialBlend = 1.0f;
        tempAudio.volume = destructionSoundVolume; // Apply volume from the slider
        tempAudio.Play();

        Destroy(tempAudioSource, clip.length);
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = $"{score} training arc targets destroyed";
    }
}
