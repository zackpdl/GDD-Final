using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;       // Vehicle (player) to follow
    public Vector3 offset = new Vector3(0, 5, -10);  // Offset from the player
    public float smoothSpeed = 0.125f;              // Smoothing factor for motion
    public float rotationSmoothSpeed = 5f;          // Smoothing for rotation

    void LateUpdate()
    {
        // Smooth position follow
        Vector3 desiredPosition = player.position + player.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Smooth rotation follow
        Quaternion desiredRotation = Quaternion.LookRotation(player.forward, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmoothSpeed * Time.deltaTime);
    }
}
