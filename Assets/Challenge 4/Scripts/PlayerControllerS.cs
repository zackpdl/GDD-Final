using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerS : MonoBehaviour
{
    private Rigidbody playerRb;
    private GameObject focalPoint;

    [Header("Movement Settings")]
    public float moveForce = 800f;     // force for normal movement
    public float maxSpeed = 15f;       // clamp max speed

    [Header("Powerup Settings")]
    public bool hasPowerup;
    public GameObject powerupIndicator;
    public int powerUpDuration = 5;
    private float normalStrength = 40f; 
    private float powerupStrength = 70f;

    [Header("Turbo Settings")]
    public ParticleSystem turboParticle;   
    public float turboBoostStrength = 20f; // impulse strength for turbo boost

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    void Update()
    {
        // Movement input
        float verticalInput = Input.GetAxis("Vertical");
        playerRb.AddForce(focalPoint.transform.forward * verticalInput * moveForce * Time.deltaTime);

        // Clamp max speed (prevents overshooting)
        if (playerRb.linearVelocity.magnitude > maxSpeed)
        {
            playerRb.linearVelocity = playerRb.linearVelocity.normalized * maxSpeed;
        }

        // Keep indicator under player
        if (powerupIndicator != null)
        {
            powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);
        }

        // Turbo boost (Spacebar)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerRb.AddForce(focalPoint.transform.forward * turboBoostStrength, ForceMode.Impulse);

            if (turboParticle != null)
            {
                turboParticle.Play();
            }
        }
    }

    // If Player collides with powerup
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);

            // Start countdown to disable powerup
            StartCoroutine(PowerupCooldown());
        }
    }

    // Coroutine for powerup duration
    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }

    // If Player collides with enemy
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            
            // correct knockback direction (enemy pushed away from player)
            Vector3 awayFromPlayer = (other.transform.position - transform.position).normalized;

            if (hasPowerup)
            {
                enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            }
            else
            {
                enemyRigidbody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }
        }
    }
}
