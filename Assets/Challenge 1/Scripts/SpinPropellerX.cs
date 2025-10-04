using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinPropellerX : MonoBehaviour
{
    public float rotationSpeed = 1000f;

    void Update()
    {
        // Rotate the propeller every frame around Z axis
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }
}
