using UnityEngine;

public class AutoRotator : MonoBehaviour
{
    // Speed of rotation
    public float speed = 20f;

    // Rotation axis and angle
    public Vector3 rotation = new Vector3(0.0f, 0.0f, 1.0f); // Default: Y-axis

    void Update()
    {
        // Rotate the object based on speed and axis
        transform.Rotate(rotation * speed * Time.deltaTime);
    }
}