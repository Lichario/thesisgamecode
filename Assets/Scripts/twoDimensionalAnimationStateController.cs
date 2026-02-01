using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class twoDimensionalAnimationStateController : MonoBehaviour
{
    Animator animator;
    float velocityZ = 0.0f;
    float velocityX = 0.0f;
    public float acceleration = 2.0f;
    public float deceleration = 2.0f;
    public float maximumWalkVelocity = 0.5f;
    public float maximumRunVelocity = 2.0f;

    int VelocityZHash;
    int VelocityXHash;

    private float spaceHoldTime = 0.0f;
    private bool runPressed = false;

    // ===================== STEALTH =====================
    private bool isStealthed = false;
    // ==================================================

    [Header("Combat")]
    public bool isInCombat = false; // updated externally (from enemies)

    [SerializeField] private AudioClip footstepClip;
    [SerializeField][Range(0f, 1f)] private float footstepVolume;
    private AudioSource footstepAudioSource;

    [SerializeField] private AudioClip catchFlameClip;
    [SerializeField][Range(0f, 1f)] private float catchFlameVolume;
    private AudioSource catchFlameAudioSource;

    [SerializeField] private AudioClip pebbleClip;
    [SerializeField][Range(0f, 1f)] private float pebbleVolume;
    private AudioSource pebbleAudioSource;

    [SerializeField] private AudioClip rollClip;
    [SerializeField][Range(0f, 1f)] private float rollVolume;
    private AudioSource rollAudioSource;

    [SerializeField] private AudioClip backstepClip;
    [SerializeField][Range(0f, 1f)] private float backstepVolume;
    private AudioSource backstepAudioSource;

    [SerializeField] private AudioClip healClip;
    [SerializeField][Range(0f, 1f)] private float healVolume;
    private AudioSource healAudioSource;

    [SerializeField] private AudioClip takingClip;
    [SerializeField][Range(0f, 1f)] private float takingVolume;
    private AudioSource takingAudioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        VelocityZHash = Animator.StringToHash("Velocity Z");
        VelocityXHash = Animator.StringToHash("Velocity X");

        footstepAudioSource = gameObject.AddComponent<AudioSource>();
        footstepAudioSource.clip = footstepClip;
        footstepAudioSource.loop = true;
        footstepAudioSource.playOnAwake = false;
        footstepAudioSource.volume = footstepVolume;
    }

    void Update()
    {
        bool isCatchFlaming = animator.GetCurrentAnimatorStateInfo(0).IsName("CatchFlaming");

        bool forwardPressed = Input.GetKey(KeyCode.W);
        bool backwardPressed = Input.GetKey(KeyCode.S);
        bool leftPressed = Input.GetKey(KeyCode.A);
        bool rightPressed = Input.GetKey(KeyCode.D);

        // ===================== STEALTH TOGGLE =====================
        if (Input.GetKeyDown(KeyCode.C))
        {
            // Access the player script to check combat status
            var playerControl = GetComponent<reSimpleSampleCharacterControl>();
            if (playerControl != null && !playerControl.isInCombat)
            {
                isStealthed = !isStealthed;
            }
            else
            {
                Debug.Log("Cannot enter stealth while in combat!");
            }
        }
        // =========================================================

        // ================= STEALTH → CATCH FLAME =================
        if (Input.GetKeyDown(KeyCode.F) && isStealthed)
        {
            // Exit stealth EXACTLY like pressing C
            isStealthed = false;

            // Immediately play CatchFlame
            animator.Play("CatchFlaming", 0);
        }
        // =========================================================

        if (Input.GetKey(KeyCode.Space))
        {
            spaceHoldTime += Time.deltaTime;
            if (spaceHoldTime >= 0.5f && !backwardPressed)
                runPressed = true;
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            spaceHoldTime = 0.0f;
            runPressed = false;
        }

        bool canSprint = !backwardPressed && (forwardPressed || leftPressed || rightPressed);
        float currentMaxVelocity = (canSprint && runPressed) ? maximumRunVelocity : maximumWalkVelocity;

        changeVelocity(forwardPressed, backwardPressed, leftPressed, rightPressed, runPressed, currentMaxVelocity);
        lockOrResetVelocity(forwardPressed, backwardPressed, leftPressed, rightPressed, runPressed, currentMaxVelocity);

        bool isMoving = Mathf.Abs(velocityZ) > 0.05f || Mathf.Abs(velocityX) > 0.05f;

        // ===================== ANIMATION =====================
        if (isStealthed)
        {
            if (isMoving)
                animator.Play("Sneak", 0);
            else
                animator.Play("StealthIdle", 0);
        }
        else if (!isCatchFlaming)
        {
            animator.SetFloat(VelocityZHash, velocityZ);
            animator.SetFloat(VelocityXHash, velocityX);
        }
        // ====================================================

        HandleCatchFlameSound();
        HandleFootstepSound();
    }

    void changeVelocity(bool forwardPressed, bool backwardPressed, bool leftPressed, bool rightPressed, bool runPressed, float currentMaxVelocity)
    {
        float accelerationSpeed = runPressed ? acceleration * 2f : acceleration;

        if (forwardPressed && velocityZ < currentMaxVelocity)
            velocityZ += Time.deltaTime * accelerationSpeed;
        if (backwardPressed && velocityZ > -currentMaxVelocity)
            velocityZ -= Time.deltaTime * accelerationSpeed;
        if (leftPressed && velocityX > -currentMaxVelocity)
            velocityX -= Time.deltaTime * accelerationSpeed;
        if (rightPressed && velocityX < currentMaxVelocity)
            velocityX += Time.deltaTime * accelerationSpeed;

        if (!forwardPressed && velocityZ > 0.0f)
            velocityZ -= Time.deltaTime * deceleration;
        if (!backwardPressed && velocityZ < 0.0f)
            velocityZ += Time.deltaTime * deceleration;
        if (!leftPressed && velocityX < 0.0f)
            velocityX += Time.deltaTime * deceleration;
        if (!rightPressed && velocityX > 0.0f)
            velocityX -= Time.deltaTime * deceleration;
    }

    void lockOrResetVelocity(bool forwardPressed, bool backwardPressed, bool leftPressed, bool rightPressed, bool runPressed, float currentMaxVelocity)
    {
        if (!forwardPressed && !backwardPressed && Mathf.Abs(velocityZ) < 0.05f)
            velocityZ = 0.0f;
        if (!leftPressed && !rightPressed && Mathf.Abs(velocityX) < 0.05f)
            velocityX = 0.0f;
    }

    private void HandleFootstepSound()
    {
        if (Mathf.Abs(velocityZ) > 0.05f || Mathf.Abs(velocityX) > 0.05f)
        {
            if (!footstepAudioSource.isPlaying)
                footstepAudioSource.Play();
        }
        else
        {
            if (footstepAudioSource.isPlaying)
                footstepAudioSource.Stop();
        }
    }

    private void HandleCatchFlameSound()
    {
        if (animator.GetCurrentAnimatorStateInfo(0).IsName("CatchFlaming") &&
            (catchFlameAudioSource == null || !catchFlameAudioSource.isPlaying))
        {
            catchFlameAudioSource ??= gameObject.AddComponent<AudioSource>();
            catchFlameAudioSource.clip = catchFlameClip;
            catchFlameAudioSource.volume = catchFlameVolume;
            catchFlameAudioSource.Play();
        }
    }
}
