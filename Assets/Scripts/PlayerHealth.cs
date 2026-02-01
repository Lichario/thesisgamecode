using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    Animator animator;
    public int health;
    public int numberOfDrPeppers;
    private bool isHealing;
    private bool isTaking;

    // Static variables to track max and current heals
    private static int maxHeals = 3;
    private static int currentHeals = 3;

    // Static list to track collected heal items
    private static HashSet<Vector3> collectedHealPositions = new HashSet<Vector3>();

    public Image[] drPeppers;
    public Sprite cherryDrPepper, drPepper;

    public AudioClip[] damageSounds;
    public AudioClip deathSound;
    private AudioSource audioSource;
    public TextMeshProUGUI healsLeftText;

    private GameObject nearbyHealItem;

    void Start()
    {
        animator = GetComponent<Animator>();
        health = Mathf.Clamp(health, 0, numberOfDrPeppers);
        UpdateHealthUI();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Reset current heals to max heals on scene start
        currentHeals = maxHeals;
        UpdateHealsLeftUI(); // Initialize heals left text

        // Disable or destroy already collected heal items
        DisableCollectedHealItems();
    }

    void Update()
    {
        isTaking = animator.GetCurrentAnimatorStateInfo(0).IsName("Taking");
        health = Mathf.Clamp(health, 0, numberOfDrPeppers);
        UpdateHealthUI();

        if (Input.GetKeyDown(KeyCode.R) && !isHealing && currentHeals > 0)
        {
            StartCoroutine(Heal(1));
        }

        // Check if "Taking" animation is active and collect nearby items
        if (isTaking && nearbyHealItem != null)
        {
            CollectHeal();
            Destroy(nearbyHealItem);
            nearbyHealItem = null;
        }
    }

    private IEnumerator Heal(int amount)
    {
        isHealing = true;
        if (animator != null)
        {
            animator.SetTrigger("Healing");
        }

        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Heal"))
        {
            yield return null;
        }

        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        health = Mathf.Clamp(health + amount, 0, numberOfDrPeppers);
        UpdateHealthUI();

        currentHeals--; // Reduce current heals
        UpdateHealsLeftUI(); // Update text when heals left changes

        isHealing = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("CatchFlameCollider1"))
        {
            TakeDamage(1);
            Debug.Log("Player hit by CatchFlame!");
        }

        if (other.gameObject.CompareTag("HealCollectible"))
        {
            nearbyHealItem = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == nearbyHealItem)
        {
            nearbyHealItem = null;
        }
    }

    private void CollectHeal()
    {
        if (nearbyHealItem != null)
        {
            // Add the position of the collected item to the list
            collectedHealPositions.Add(nearbyHealItem.transform.position);

            maxHeals++; // Increase max heals
            currentHeals++; // Also increase current heals to match max
            UpdateHealsLeftUI(); // Update text when heals left changes
        }
    }

    private void DisableCollectedHealItems()
    {
        // Find all objects tagged as HealCollectible in the scene
        GameObject[] healItems = GameObject.FindGameObjectsWithTag("HealCollectible");

        foreach (GameObject item in healItems)
        {
            // Check if the item's position matches any in the collected list
            if (collectedHealPositions.Contains(item.transform.position))
            {
                // Destroy or disable the object
                Destroy(item);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, numberOfDrPeppers);

        PlayRandomDamageSound();

        UpdateHealthUI();

        if (health <= 0)
        {
            HandleDeath();
        }
    }

    private void UpdateHealthUI()
    {
        for (int i = 0; i < drPeppers.Length; i++)
        {
            if (i < health)
            {
                drPeppers[i].sprite = drPepper;
                drPeppers[i].rectTransform.localScale = new Vector3(2f, 2f, 1f);
            }
            else
            {
                drPeppers[i].sprite = cherryDrPepper;
                drPeppers[i].rectTransform.localScale = new Vector3(2.5f, 2.3f, 1f);
            }

            drPeppers[i].enabled = i < numberOfDrPeppers;
        }
    }

    private void UpdateHealsLeftUI()
    {
        if (healsLeftText != null)
        {
            healsLeftText.text = currentHeals.ToString(); // Only show current heals
        }
    }

    private void HandleDeath()
    {
        Debug.Log("Player has died!");

        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }

        StartCoroutine(WaitForDeathSound());
    }

    private void PlayRandomDamageSound()
    {
        if (damageSounds.Length > 0 && audioSource != null)
        {
            int randomIndex = Random.Range(0, damageSounds.Length);
            AudioClip randomSound = damageSounds[randomIndex];
            audioSource.PlayOneShot(randomSound);
        }
    }

    private IEnumerator WaitForDeathSound()
    {
        if (deathSound != null)
        {
            yield return new WaitForSeconds(deathSound.length);
        }

        SceneManager.LoadScene(3); // When scene reloads, currentHeals resets to maxHeals
    }
}
