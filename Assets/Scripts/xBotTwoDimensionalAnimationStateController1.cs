using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class xBotTwoDimensionalAnimationStateController : MonoBehaviour
{
    Animator animator;
    float velocityZ = 0.0f;
    float velocityX = 0.0f;
    public float acceleration = 2.0f;
    public float deceleration = 2.0f;
    public float maximumWalkVelocity = 0.5f;
    public float maximumRunVelocity = 2.0f;

    // Increase performance
    int VelocityZHash;
    int VelocityXHash;

    // Timer for Space bar hold
    private float spaceHoldTime = 0.0f;
    private bool runPressed = false;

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
        // Search the gameobject this script is attached to and get the animator component
        animator = GetComponent<Animator>();
        VelocityZHash = Animator.StringToHash("Velocity Z");
        VelocityXHash = Animator.StringToHash("Velocity X");

        if (animator == null)
        {
            Debug.LogError($"Animator component is missing on {gameObject.name}!");
            enabled = false;
            return;
        }

        // Initialize Footstep Audio
        footstepAudioSource = gameObject.AddComponent<AudioSource>();
        footstepAudioSource.clip = footstepClip;
        footstepAudioSource.loop = true;
        footstepAudioSource.playOnAwake = false;
        footstepAudioSource.volume = footstepVolume;
    }

    void changeVelocity(bool forwardPressed, bool backwardPressed, bool leftPressed, bool rightPressed, bool runPressed, float currentMaxVelocity)
    {
        // Calculate the speed based on direction
        float accelerationSpeed = acceleration;

        // Determine if we are sprinting and adjust acceleration/deceleration accordingly
        if (runPressed)
        {
            accelerationSpeed = acceleration * 2f; // Faster acceleration when sprinting
        }

        // Walking and sprinting velocity adjustments
        if (forwardPressed && velocityZ < currentMaxVelocity)
        {
            velocityZ += Time.deltaTime * accelerationSpeed;
        }

        if (backwardPressed && velocityZ > -currentMaxVelocity)
        {
            velocityZ -= Time.deltaTime * accelerationSpeed;
        }

        if (leftPressed && velocityX > -currentMaxVelocity)
        {
            velocityX -= Time.deltaTime * accelerationSpeed;
        }

        if (rightPressed && velocityX < currentMaxVelocity)
        {
            velocityX += Time.deltaTime * accelerationSpeed;
        }

        // Deceleration
        if (!forwardPressed && velocityZ > 0.0f)
        {
            velocityZ -= Time.deltaTime * deceleration;
        }

        if (!backwardPressed && velocityZ < 0.0f)
        {
            velocityZ += Time.deltaTime * deceleration;
        }

        if (!leftPressed && velocityX < 0.0f)
        {
            velocityX += Time.deltaTime * deceleration;
        }

        if (!rightPressed && velocityX > 0.0f)
        {
            velocityX -= Time.deltaTime * deceleration;
        }
    }

    void lockOrResetVelocity(bool forwardPressed, bool backwardPressed, bool leftPressed, bool rightPressed, bool runPressed, float currentMaxVelocity)
    {
        // reset velocityZ
        if (!forwardPressed && !backwardPressed && velocityZ != 0.0f && (velocityZ > -0.05f && velocityZ < 0.05f))
        {
            velocityZ = 0.0f;
        }

        // reset velocityX
        if (!leftPressed && !rightPressed && velocityX != 0.0f && (velocityX > -0.05f && velocityX < 0.05f))
        {
            velocityX = 0.0f;
        }

        // lock forward
        if (forwardPressed && runPressed && velocityZ > currentMaxVelocity)
        {
            velocityZ = currentMaxVelocity;
        }
        // decelerate to the maximum walk velocity
        else if (forwardPressed && velocityZ > currentMaxVelocity)
        {
            velocityZ -= Time.deltaTime * deceleration;
            if (velocityZ > currentMaxVelocity && velocityZ < (currentMaxVelocity + 0.05))
            {
                velocityZ = currentMaxVelocity;
            }
        }
        else if (forwardPressed && velocityZ < currentMaxVelocity && velocityZ > (currentMaxVelocity - 0.05f))
        {
            velocityZ = currentMaxVelocity;
        }

        // lock backward
        if (backwardPressed && velocityZ < -currentMaxVelocity)
        {
            velocityZ = -currentMaxVelocity;
        }
        // decelerate to the maximum walk velocity
        else if (backwardPressed && velocityZ < -currentMaxVelocity)
        {
            velocityZ += Time.deltaTime * deceleration;
            if (velocityZ < -currentMaxVelocity && velocityZ > (-currentMaxVelocity - 0.05))
            {
                velocityZ = -currentMaxVelocity;
            }
        }
        else if (backwardPressed && velocityZ > -currentMaxVelocity && velocityZ < (-currentMaxVelocity + 0.05f))
        {
            velocityZ = -currentMaxVelocity;
        }

        // locking left
        if (leftPressed && runPressed && velocityX < -currentMaxVelocity)
        {
            velocityX = -currentMaxVelocity;
        }
        else if (leftPressed && velocityX < -currentMaxVelocity)
        {
            velocityX += Time.deltaTime * deceleration;
            if (velocityX < -currentMaxVelocity && velocityX > (-currentMaxVelocity - 0.05f))
            {
                velocityX = -currentMaxVelocity;
            }
        }
        else if (leftPressed && velocityX > -currentMaxVelocity && velocityX < (-currentMaxVelocity + 0.05f))
        {
            velocityX = -currentMaxVelocity;
        }

        // locking right
        if (rightPressed && runPressed && velocityX > currentMaxVelocity)
        {
            velocityX = currentMaxVelocity;
        }
        else if (rightPressed && velocityX > currentMaxVelocity)
        {
            velocityX -= Time.deltaTime * deceleration;
            if (velocityX > currentMaxVelocity && velocityX < (currentMaxVelocity + 0.05))
            {
                velocityX = currentMaxVelocity;
            }
        }
        else if (rightPressed && velocityX < currentMaxVelocity && velocityX > (currentMaxVelocity - 0.05f))
        {
            velocityX = currentMaxVelocity;
        }
    }

    void Update()
    {
        // Get key input from player
        bool forwardPressed = Input.GetKey(KeyCode.W);
        bool backwardPressed = Input.GetKey(KeyCode.S);
        bool leftPressed = Input.GetKey(KeyCode.A);
        bool rightPressed = Input.GetKey(KeyCode.D);  

        // Track Space bar hold time
        if (Input.GetKey(KeyCode.Space))
        {
            spaceHoldTime += Time.deltaTime;

            // Run if space is held for 0.5 seconds or more, but not if moving backward
            if (spaceHoldTime >= 0.5f && !backwardPressed)  // Prevent sprint when moving backward
            {
                runPressed = true;
            }
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {
            // Reset variables after releasing space
            spaceHoldTime = 0.0f;
            runPressed = false;
        }
        

        // Set current maxVelocity
        bool canSprint = !backwardPressed && (forwardPressed || leftPressed || rightPressed);
        float currentMaxVelocity = (canSprint && runPressed) ? maximumRunVelocity : maximumWalkVelocity;

        // Handle changes in velocity
        changeVelocity(forwardPressed, backwardPressed, leftPressed, rightPressed, runPressed, currentMaxVelocity);
        lockOrResetVelocity(forwardPressed, backwardPressed, leftPressed, rightPressed, runPressed, currentMaxVelocity);

        // Set the parameters to our local variables values
        animator.SetFloat(VelocityZHash, velocityZ);
        animator.SetFloat(VelocityXHash, velocityX);

        HandleTakingSound();
        HandleHealSound();
        HandleBackstepSound();
        HandleRollSound();
        HandleCastingPebbleSound();
        HandleCatchFlameSound();
        HandleFootstepSound(); // Handle footstep sound
    }

    private void HandleFootstepSound()
    {
        // Check if Rolling, CatchFlaming, Backstep, or Pebbling animation is playing
        bool isRolling = animator.GetCurrentAnimatorStateInfo(0).IsName("Rolling");
        bool isCatchFlaming = animator.GetCurrentAnimatorStateInfo(0).IsName("CatchFlaming");
        bool isBackstepping = animator.GetCurrentAnimatorStateInfo(0).IsName("Backstep");
        bool isPebbling = animator.GetCurrentAnimatorStateInfo(0).IsName("Pebble"); // Added check for Pebbling animation
        bool isHealing = animator.GetCurrentAnimatorStateInfo(0).IsName("Heal");
        bool isTaking = animator.GetCurrentAnimatorStateInfo(0).IsName("Taking");

        // Check if character is moving
        bool isMoving = Mathf.Abs(velocityZ) > 0.05f || Mathf.Abs(velocityX) > 0.05f;

        // Determine if character is running and if speed exceeds 1.5f
        bool isRunning = Mathf.Abs(velocityZ) > maximumWalkVelocity || Mathf.Abs(velocityX) > maximumWalkVelocity;
        bool isFastEnough = Mathf.Sqrt(velocityZ * velocityZ + velocityX * velocityX) >= 1.5f;

        // Adjust pitch based on speed and running state
        footstepAudioSource.pitch = isRunning && isFastEnough ? 0.9f : 0.5f;

        // Suppress footstep sound during Rolling, CatchFlaming, Backstep, or Pebbling animations
        if ((isRolling || isCatchFlaming || isBackstepping || isPebbling || isHealing || isTaking) && footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
        else if (isMoving && !isRolling && !isCatchFlaming && !isBackstepping && !isPebbling && !isHealing && !isTaking && !footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Play();
        }
        else if (!isMoving && footstepAudioSource.isPlaying)
        {
            footstepAudioSource.Stop();
        }
    }
    private void HandleCatchFlameSound()
    {
        // Check if the "CatchFlaming" animation is playing
        bool isCatchFlaming = animator.GetCurrentAnimatorStateInfo(0).IsName("CatchFlaming");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isCatchFlaming && (catchFlameAudioSource == null || !catchFlameAudioSource.isPlaying))
        {
            if (catchFlameAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                catchFlameAudioSource = gameObject.AddComponent<AudioSource>();
                catchFlameAudioSource.clip = catchFlameClip;
                catchFlameAudioSource.volume = catchFlameVolume;
                catchFlameAudioSource.loop = false; // Play sound only once
                catchFlameAudioSource.playOnAwake = false;
            }

            catchFlameAudioSource.pitch = 1.4f;
            // Play the sound
            catchFlameAudioSource.Play();
        }
    }

    private void HandleCastingPebbleSound()
    {
        // Check if the "CatchFlaming" animation is playing
        bool isPebbling = animator.GetCurrentAnimatorStateInfo(0).IsName("Pebble");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isPebbling && (pebbleAudioSource == null || !pebbleAudioSource.isPlaying))
        {
            if (pebbleAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                pebbleAudioSource = gameObject.AddComponent<AudioSource>();
                pebbleAudioSource.clip = pebbleClip;
                pebbleAudioSource.volume = pebbleVolume;
                pebbleAudioSource.loop = false; // Play sound only once
                pebbleAudioSource.playOnAwake = false;
            }

            pebbleAudioSource.pitch = 1.4f;
            // Play the sound
            pebbleAudioSource.Play();
        }
    }
    private void HandleRollSound()
    {
        // Check if the "Rolling" animation is playing
        bool isRolling = animator.GetCurrentAnimatorStateInfo(0).IsName("Rolling");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isRolling && (rollAudioSource == null || !rollAudioSource.isPlaying))
        {
            if (rollAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                rollAudioSource = gameObject.AddComponent<AudioSource>();
                rollAudioSource.clip = rollClip;
                rollAudioSource.volume = rollVolume;
                rollAudioSource.loop = false; // Play sound only once
                rollAudioSource.playOnAwake = false;
            }

            rollAudioSource.pitch = 0.63f;
            // Play the sound
            rollAudioSource.Play();
        }
    }
    private void HandleBackstepSound()
    {
        // Check if the "Backsteping" animation is playing
        bool isBacksteping = animator.GetCurrentAnimatorStateInfo(0).IsName("Backstep");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isBacksteping && (backstepAudioSource == null || !backstepAudioSource.isPlaying))
        {
            if (backstepAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                backstepAudioSource = gameObject.AddComponent<AudioSource>();
                backstepAudioSource.clip = backstepClip;
                backstepAudioSource.volume = backstepVolume;
                backstepAudioSource.loop = false; // Play sound only once
                backstepAudioSource.playOnAwake = false;
            }

            backstepAudioSource.pitch = 1.2f;
            // Play the sound
            backstepAudioSource.Play();
        }
    }
    private void HandleHealSound()
    {
        // Check if the "Heal" animation is playing
        bool isHealing = animator.GetCurrentAnimatorStateInfo(0).IsName("Heal");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isHealing && (healAudioSource == null || !healAudioSource.isPlaying))
        {
            if (healAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                healAudioSource = gameObject.AddComponent<AudioSource>();
                healAudioSource.clip = healClip;
                healAudioSource.volume = healVolume;
                healAudioSource.loop = false; // Play sound only once
                healAudioSource.playOnAwake = false;
            }

            healAudioSource.pitch = 0.9f;
            // Play the sound
            healAudioSource.Play();
        }
    }
    private void HandleTakingSound()
    {
        // Check if the "Taking" animation is playing
        bool isTaking = animator.GetCurrentAnimatorStateInfo(0).IsName("Taking");

        // If the animation is playing and the sound isn't already playing, play the sound
        if (isTaking && (takingAudioSource == null || !takingAudioSource.isPlaying))
        {
            if (takingAudioSource == null)
            {
                // Initialize the AudioSource if it doesn't exist
                takingAudioSource = gameObject.AddComponent<AudioSource>();
                takingAudioSource.clip = takingClip;
                takingAudioSource.volume = takingVolume;
                takingAudioSource.loop = false; // Play sound only once
                takingAudioSource.playOnAwake = false;
            }

            takingAudioSource.pitch = 1.0f;
            // Play the sound
            takingAudioSource.Play();
        }
    }
}