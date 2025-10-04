using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;                // Assign in Inspector
    private Vector3 offset = new Vector3(30, 0, 10); // Beside the plane

    void LateUpdate()
    {
        // Set camera position based on offset from the plane
        transform.position = plane.transform.position + offset;
    }
}
