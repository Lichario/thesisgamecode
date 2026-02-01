using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;

    // Animation Hashes
    private int isRunningHash;
    private int isRollingHash;
    private int isCatchFlamingHash;

    [Header("Footstep Sound Settings")]
    [SerializeField] private AudioClip footstepClip;
    [SerializeField][Range(0f, 1f)] private float footstepVolume = 1f;
    private AudioSource footstepAudioSource;

    void Start()
    {
        // Animator Setup
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError($"Animator component is missing on {gameObject.name}!");
            enabled = false;
            return;
        }

        // Cache Animator Hashes
        isRunningHash = Animator.StringToHash("isRunning");
        isRollingHash = Animator.StringToHash("isRolling");
        isCatchFlamingHash = Animator.StringToHash("isCatchFlaming");

        // Initialize Footstep Audio
        footstepAudioSource = gameObject.AddComponent<AudioSource>();
        footstepAudioSource.clip = footstepClip;
        footstepAudioSource.loop = true;
        footstepAudioSource.playOnAwake = false;
        footstepAudioSource.volume = footstepVolume;
    }

    void Update()
    {
        HandlePlayerInput(); // Player-specific input processing
        HandleFootstepSound(); // Manage footstep sounds
        footstepAudioSource.volume = footstepVolume; // Ensure consistent volume
    }

    private void HandlePlayerInput()
    {
        // Player Inputs for Animation
        bool rollPressed = Input.GetKeyDown(KeyCode.Space);
        bool catchFlamePressed = Input.GetMouseButtonDown(0);

        animator.SetBool(isRollingHash, rollPressed);
        animator.SetBool(isCatchFlamingHash, catchFlamePressed);

        // Detect Movement
        bool isMoving = Input.GetKey("w") || Input.GetKey("s") || Input.GetKey("a") || Input.GetKey("d");
        animator.SetBool(isRunningHash, isMoving);
    }

    private void HandleFootstepSound()
    {
        bool isRunning = animator.GetCurrentAnimatorStateInfo(0).IsName("Running");

        if (isRunning)
        {
            PlayFootstepSound();
        }
        else
        {
            StopFootstepSound();
        }
    }

    private void PlayFootstepSound()
    {
        if (!footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Play();
        }
    }

    private void StopFootstepSound()
    {
        if (footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
    }
}
