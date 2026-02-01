using UnityEngine;

public class Pebble : MonoBehaviour
{
    public GameObject pebble;
    public float pebbleSpeed;
    public int pebbleDamage = 100; // Damage dealt by the pebble
    public float pebbleLifetime = 2f; // Time before the pebble is destroyed (in seconds)

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            //pebble.transform.parent = null;
            GameObject gliPebble = Instantiate(pebble, transform) as GameObject;
            Rigidbody rb = gliPebble.GetComponent<Rigidbody>();
            rb.linearVelocity = transform.forward * pebbleSpeed; // Use linearVelocity as per your existing setup

            // Attach the PebbleDamage script to the instantiated pebble
            PebbleDamage pebbleDamageScript = gliPebble.AddComponent<PebbleDamage>();
            pebbleDamageScript.damage = pebbleDamage; // Set the damage value

            Destroy(gliPebble, pebbleLifetime);
        }
    }
}

// New script for handling pebble damage on collision
public class PebbleDamage : MonoBehaviour
{
    public int damage; // Damage dealt by the pebble

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object has a damageable component
        var enemy = collision.gameObject.GetComponent<EnemyScript_NoNavMesh>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage); // Apply damage
            Debug.Log($"Pebble hit {collision.gameObject.name}, dealing {damage} damage!");
        }

        // Destroy the pebble after hitting an object
        Destroy(gameObject);
    }
}