using UnityEngine;

public class PebbleAI : MonoBehaviour
{
    public GameObject pebblePrefab; // Prefab for the pebble
    public float pebbleSpeed = 10f; // Speed of the pebble
    public int pebbleDamage = 100; // Damage dealt by the pebble
    public float pebbleLifetime = 2f; // Time before the pebble is destroyed
    public float throwInterval = 3f; // Time interval between pebble throws

    private Transform target; // The AI's target
    private float nextThrowTime;

    private void Start()
    {
        // Assuming the player has a tag "Player", set the target to the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }

        // Check if pebblePrefab is assigned
        if (pebblePrefab == null)
        {
            Debug.LogError("Pebble Prefab is not assigned to the PebbleAI script.");
        }
    }

    private void Update()
    {
        // If there's no target or prefab, do nothing
        if (target == null || pebblePrefab == null) return;

        // Check if it's time to throw a pebble
        if (Time.time >= nextThrowTime)
        {
            ThrowPebble();
            nextThrowTime = Time.time + throwInterval; // Schedule the next throw
        }
    }

    private void ThrowPebble()
    {
        // Instantiate a pebble at a position slightly in front of the enemy
        Vector3 spawnPosition = transform.position + transform.forward * 1.5f; // Adjust offset as needed
        GameObject pebble = Instantiate(pebblePrefab, spawnPosition, Quaternion.identity);

        Rigidbody rb = pebble.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Calculate the direction towards the target and apply velocity
            Vector3 direction = (target.position - transform.position).normalized;
            rb.linearVelocity = direction * pebbleSpeed; // Apply velocity to the pebble
        }

        // Set the damage value if the prefab contains a PebbleDamage component
        PebbleDamage pebbleDamageScript = pebble.GetComponent<PebbleDamage>();
        if (pebbleDamageScript != null)
        {
            pebbleDamageScript.damage = pebbleDamage;
        }

        // Destroy the pebble after a set lifetime
        Destroy(pebble, pebbleLifetime);
    }
}
