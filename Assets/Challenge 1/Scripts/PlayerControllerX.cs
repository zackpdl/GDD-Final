using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed = 20f;               // Forward speed
    public float rotationSpeed = 50f;       // Pitching speed
    private float verticalInput;            // Input for up/down arrows

    // FixedUpdate is called every physics frame
    void FixedUpdate()
    {
        // Get the user's vertical input (arrow keys)
        verticalInput = Input.GetAxis("Vertical");

        // Move the plane forward at a consistent speed
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Tilt the plane up/down only when user presses input
        transform.Rotate(Vector3.right * rotationSpeed * verticalInput * Time.deltaTime);
    }
}
