using UnityEngine;

public class ShowPointer : MonoBehaviour
{
    void Start()
    {
        // Ensure cursor is visible and not locked
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
