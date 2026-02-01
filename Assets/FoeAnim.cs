using UnityEngine;

public class AnimationStateController : MonoBehaviour
{
    private Animator animator;

    // Animation Hashes
    private int isRunningHash;
    private int isRollingHash;
    private int isCatchFlamingHash;

    [Header("Footstep Sound Settings")]
    [SerializeField] private AudioClip footstepClip;
    [SerializeField][Range(0f, 1f)] private float footstepVolume = 1f;
    [SerializeField] private float footstepMinDistance = 1f; // Min hearing distance
    [SerializeField] private float footstepMaxDistance = 5f; // Max hearing distance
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

        // Set 3D Sound Parameters
        footstepAudioSource.spatialBlend = 1f; // 3D sound
        footstepAudioSource.minDistance = footstepMinDistance;
        footstepAudioSource.maxDistance = footstepMaxDistance;
        footstepAudioSource.rolloffMode = AudioRolloffMode.Linear; // Adjust rolloff as needed
    }

    void Update()
    {
        HandleFootstepSound(); // Manage footstep sounds
        footstepAudioSource.volume = footstepVolume; // Ensure consistent volume
    }

    /// <summary>
    /// Ends the enemy's CatchFlaming animation (triggered by Animation Event).
    /// </summary>
    public void EndCatchFlame()
    {
        Debug.Log("Enemy EndCatchFlame called!");
        animator.ResetTrigger(isCatchFlamingHash); // Reset trigger to allow re-entry
    }

    /// <summary>
    /// External method for setting animation states (for enemies).
    /// </summary>
    public void SetAnimationState(string stateName, bool value)
    {
        if (stateName == "isRunning")
        {
            animator.SetBool(isRunningHash, value);
        }
        else if (stateName == "isRolling")
        {
            animator.SetBool(isRollingHash, value);
        }
        else if (stateName == "isCatchFlaming" && value)
        {
            animator.SetTrigger(isCatchFlamingHash); // Use Trigger for attacks
        }
    }

    /// <summary>
    /// Resets all animation states for enemies to prevent conflicting inputs.
    /// </summary>
    public void ResetEnemyAnimations()
    {
        animator.SetBool(isRunningHash, false);
        animator.SetBool(isRollingHash, false);
        animator.ResetTrigger(isCatchFlamingHash); // Ensure trigger resets
    }

    /// <summary>
    /// Handles footstep sound playback based on the animation state.
    /// </summary>
    private void HandleFootstepSound()
    {
        bool isRunning = animator.GetCurrentAnimatorStateInfo(0).IsName("Running") || animator.GetCurrentAnimatorStateInfo(0).IsName("EnemyRunning");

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