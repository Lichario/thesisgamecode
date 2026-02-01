using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public Transform target; // The target the camera follows

    void Awake()
    {
        // Lock and hide the cursor at the start
        LockCursor();
    }

    void Update()
    {
        // If the Escape key is pressed, unlock the cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }

        // If the left mouse button is pressed, lock the cursor
        if (Input.GetMouseButtonDown(0))
        {
            LockCursor();
        }
    }

    // Function to lock the cursor
    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Function to unlock the cursor
    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}