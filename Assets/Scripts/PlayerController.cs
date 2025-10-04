using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 20.0f;          // Forward/backward speed
    public float turnSpeed = 50.0f;      // Turning speed
    public float jumpForce = 5.0f;       // Jumping force
    public float gravityModifier = 1.0f; // Extra gravity strength
    public bool canJump = true;          // Enable/disable jump

    private float horizontalInput;
    private float verticalInput;
    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();

        // Adjust gravity (optional)
        Physics.gravity *= gravityModifier;
    }

    void Update()
    {
        // Get player input
        horizontalInput = Input.GetAxis("Horizontal"); // A/D or ←/→
        verticalInput = Input.GetAxis("Vertical");     // W/S or ↑/↓

        // Move the vehicle forward/backward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);

        // Turn the vehicle left/right
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput);

        // Jump if spacebar is pressed and jump is enabled
        if (canJump && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
