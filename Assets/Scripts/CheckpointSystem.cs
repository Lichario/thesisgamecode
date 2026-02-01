using UnityEngine;
using UnityEngine.UI;

public class CheckpointSystem : MonoBehaviour
{
    public GameObject character;
    public Image checkpointIcon;

    [Header("Spawn Points")]
    private Vector3 checkpointSpawnPoint = new Vector3(28.0f, 42.14f, 35.0f);
    private Vector3 worldCheckpointSpawnPoint = new Vector3(38.6f, 40.03f, 89.9f);
    private Vector3 currentSpawnPoint;

    private bool isCheckpointActive = false;

    private void Start()
    {
        if (character == null)
        {
            Debug.LogError("Character reference is missing!");
            return;
        }

        // Initialize spawn point
        if (PlayerPrefs.HasKey("CheckpointX"))
        {
            float x = PlayerPrefs.GetFloat("CheckpointX");
            float y = PlayerPrefs.GetFloat("CheckpointY");
            float z = PlayerPrefs.GetFloat("CheckpointZ");
            currentSpawnPoint = new Vector3(x, y, z);
            isCheckpointActive = currentSpawnPoint == checkpointSpawnPoint;
        }
        else
        {
            currentSpawnPoint = worldCheckpointSpawnPoint;
            isCheckpointActive = false;
        }

        character.transform.position = currentSpawnPoint;
        UpdateCheckpointIcon();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            currentSpawnPoint = checkpointSpawnPoint;
            isCheckpointActive = true;
            SaveCheckpoint();
            UpdateCheckpointIcon();
            Debug.Log("Checkpoint activated! Icon should be visible.");
        }
        else if (other.CompareTag("WorldIsCheckpoint"))
        {
            currentSpawnPoint = worldCheckpointSpawnPoint;
            isCheckpointActive = false;
            SaveCheckpoint();
            UpdateCheckpointIcon();
            Debug.Log("World checkpoint activated. Icon should be hidden.");
        }
    }

    private void UpdateCheckpointIcon()
    {
        if (checkpointIcon != null)
        {
            checkpointIcon.enabled = isCheckpointActive; // Changed from gameObject.SetActive
            Debug.Log($"Icon visibility set to: {isCheckpointActive}");
        }
        else
        {
            Debug.LogWarning("CheckpointIcon reference is null!");
        }
    }

    public void Respawn()
    {
        if (character == null) return;
        character.transform.position = currentSpawnPoint;
    }

    private void SaveCheckpoint()
    {
        PlayerPrefs.SetFloat("CheckpointX", currentSpawnPoint.x);
        PlayerPrefs.SetFloat("CheckpointY", currentSpawnPoint.y);
        PlayerPrefs.SetFloat("CheckpointZ", currentSpawnPoint.z);
        PlayerPrefs.Save();
    }
}